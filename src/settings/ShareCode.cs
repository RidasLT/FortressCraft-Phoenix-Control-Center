using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace PhoenixControlCenter
{
    internal static class Release { internal const string Version="0.2.1", Edition="Public Edition"; }

    // One shareable setting. Null means "the game's own value" and exists only where the menu has it too.
    internal sealed class ShareItem
    {
        internal string Key,Label;
        internal int Min,Max;
        internal bool Optional;
        internal Func<int?> Get;
        internal Action<int?> Set;
        internal Func<int,string> Show;
        internal string Text(int? v)=>v.HasValue?Show(v.Value):"Game value";
        internal bool Valid(int? v)=>v.HasValue?v>=Min && v<=Max:Optional;
    }

    // Text form of the settings list: PCC<schema>-<Base32>. Letters and digits only, so chats do not alter it.
    // Bytes: schema, mod version (3), fingerprint (4), count, count x int16, first 6 bytes of SHA-256 of all before.
    // Keys are not in the code: the fingerprint proves that both sides mean the same settings, order and ranges.
    // Schema must be raised when any shared setting is added, removed, reordered, gets another range or another meaning.
    internal sealed class ShareCode
    {
        internal const int Schema=1,MaxText=2048,Header=9,Sum=6;
        // Schemas whose meaning was checked against this build. A code of any other schema is refused.
        static readonly int[] Verified={1};
        const short Game=short.MinValue;
        const string Letters="ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        internal string Version;
        internal int?[] Values;

        internal static uint Fingerprint(List<ShareItem> items)
        {
            var b=new StringBuilder();
            foreach(var i in items)b.Append(FormattableString.Invariant($"{i.Key}|{i.Min}|{i.Max}|{(i.Optional?1:0)}\n"));
            var h=Hash(Encoding.UTF8.GetBytes(b.ToString()),-1);
            return (uint)(h[0]<<24|h[1]<<16|h[2]<<8|h[3]);
        }
        static byte[] Hash(byte[] data,int count)
        {
            using var sha=SHA256.Create();
            return sha.ComputeHash(data,0,count<0?data.Length:count);
        }
        internal static string Encode(List<ShareItem> items,IReadOnlyList<int?> values,string version=Release.Version,int schema=Schema)
        {
            var v=version.Split('.');uint f=Fingerprint(items);
            var d=new List<byte>{(byte)schema,byte.Parse(v[0]),byte.Parse(v[1]),byte.Parse(v[2]),(byte)(f>>24),(byte)(f>>16),(byte)(f>>8),(byte)f,(byte)items.Count};
            foreach(int? x in values){short s=x.HasValue?checked((short)x.Value):Game;d.Add((byte)(s>>8));d.Add((byte)s);}
            return Write(schema,d);
        }
        internal static string Write(int schema,List<byte> d)
        {
            var h=Hash(d.ToArray(),-1);for(int i=0;i<Sum;i++)d.Add(h[i]);
            return "PCC"+schema+"-"+Base32(d);
        }
        static string Base32(IReadOnlyList<byte> d)
        {
            var t=new StringBuilder();int bits=0,n=0;
            foreach(byte b in d){bits=bits<<8|b;n+=8;while(n>=5){n-=5;t.Append(Letters[bits>>n&31]);}bits&=(1<<n)-1;}
            if(n>0)t.Append(Letters[bits<<(5-n)&31]);
            return t.ToString();
        }

        // Returns null and a reason for the player, or a fully checked code. Changes nothing.
        internal static ShareCode Decode(string text,List<ShareItem> list,out string error)
        {
            error=null;ShareCode Bad(string why,out string e){e=why;return null;}
            if(string.IsNullOrWhiteSpace(text))return Bad("The clipboard has no text.",out error);
            if(text.Length>MaxText)return Bad($"Too long for a settings code ({text.Length} characters).",out error);
            var clean=new StringBuilder();
            foreach(char c in text)if(!char.IsWhiteSpace(c) && c!='`')clean.Append(c>='a' && c<='z'?(char)(c-32):c); // line breaks and code marks of chats
            string s=clean.ToString();
            int b=s.IndexOf('-');
            if(b<0 || !s.StartsWith("PCC",StringComparison.Ordinal))return Bad("This is not a Phoenix Control Center settings code.",out error);
            string body=s.Substring(b+1);
            var d=new List<byte>();int bits=0,n=0;
            foreach(char c in body)
            {
                int v=Letters.IndexOf(c);
                if(v<0)return Bad("The code is damaged: it contains a character that cannot occur.",out error);
                bits=bits<<5|v;n+=5;if(n>=8){n-=8;d.Add((byte)(bits>>n));bits&=(1<<n)-1;}
            }
            if(d.Count<Header+Sum)return Bad("The code is incomplete. Copy all of it.",out error);
            var h=Hash(d.ToArray(),d.Count-Sum);bool same=Base32(d)==body;
            for(int i=0;i<Sum;i++)same&=h[i]==d[d.Count-Sum+i];
            if(!same)return Bad("The code is damaged or incomplete: its checksum does not match.",out error);
            string version=d[1]+"."+d[2]+"."+d[3];
            if(Array.IndexOf(Verified,(int)d[0])<0)return Bad($"Made by mod {version} with settings schema {d[0]}. This mod reads only schema {Schema}.",out error);
            if(s.Substring(0,b)!="PCC"+d[0])return Bad("The code is damaged: its type does not match its content.",out error);
            if((uint)(d[4]<<24|d[5]<<16|d[6]<<8|d[7])!=Fingerprint(list))return Bad($"Made by mod {version} with a different list of settings. It is not compatible.",out error);
            if(d[8]!=list.Count || d.Count!=Header+2*list.Count+Sum)return Bad("The code has a wrong length for its settings.",out error);
            var values=new int?[list.Count];
            for(int i=0;i<values.Length;i++)
            {
                short v=(short)(d[Header+2*i]<<8|d[Header+2*i+1]);
                values[i]=v==Game?(int?)null:v;
                if(!list[i].Valid(values[i]))return Bad($"Not allowed: {list[i].Label} = {(v==Game?"no value":v.ToString())} (allowed {list[i].Min} to {list[i].Max}).",out error);
            }
            return new ShareCode{Version=version,Values=values};
        }
    }
}
