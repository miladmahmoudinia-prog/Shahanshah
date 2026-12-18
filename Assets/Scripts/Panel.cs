using System.Collections.Generic;
using static Shahanshah.Lettering;

namespace Shahanshah
{
    // One layout drives both the touch targets and the painted HUD.
    public sealed class Panel
    {
        public const int Width=360;
        const int Ink=0x102630, Deep=0x0b1c25, Paper=0xffedc3, Faint=0xaac6bf,
            Amber=0xffc15e, Mint=0x63e2bd, Coral=0xff9179, Slate=0x1f4049;
        public enum Action { None, West, Center, East, Build, Move, Battle, Reset, Open, Close }
        public struct Draw
        {
            public float x,y,w,h;
            public int color;
            public int[] glyph;
        }
        struct Area
        {
            public float x,y,w,h;
            public Action command;
        }
        public readonly List<Draw> paint=new List<Draw>(128);
        readonly List<Area> areas=new List<Area>(8);
        public float scale, center;
        static readonly int[][] Towers={Left,Mid,Right};

        public Action Hit(float x,float y)
        {
            foreach(var a in areas)
                if(x>=a.x && x<a.x+a.w && y>=a.y && y<a.y+a.h) return a.command;
            return Action.None;
        }
        void HitBox(Action command,float x,float y,float w,float h)
        { areas.Add(new Area{command=command,x=x,y=y,w=w,h=h}); }
        void Fill(float x,float y,float w,float h,int c,int[] glyph=null)
        { paint.Add(new Draw{x=x,y=y,w=w,h=h,color=c,glyph=glyph}); }
        void Tile(float x,float y,float w,float h,int c)
        {
            Fill(x+5,y,w-10,h,c); Fill(x,y+5,5,h-10,c); Fill(x+w-5,y+5,5,h-10,c);
        }
        void Label(int[] glyph,float x,float y,float size,int c,float max=330)
        {
            float s=System.Math.Min(size/52f,max/glyph[2]);
            float w=glyph[2]*s,h=glyph[3]*s;
            Fill(x-w/2,y-h/2,w,h,c,glyph);
        }
        void Number(int n,float x,float y,float size,int c)
        {
            if(n>=10)
            {
                Label(Digits[(n/10)%10],x-size*.29f,y,size,c);
                x+=size*.29f;
            }
            Label(Digits[n%10],x,y,size,c);
        }
        void Button(Action command,int[] text,float x,float y,int c,int fg)
        {
            Tile(x-151,y+4,302,66,Deep);
            Tile(x-151,y,302,66,c);
            Label(text,text==Upgrade?x+38:x,y+33,25,fg,text==Upgrade?178:269);
            if(command!=Action.None) HitBox(command,x-151,y,302,66);
        }
        void Metric(int[] label,int n,float x,int c)
        {
            Label(label,x,111,19,Faint);
            Number(n,x,152,34,c);
        }
        public void Layout(Defence g,int selected,float width,bool busy,bool help)
        {
            paint.Clear(); areas.Clear();
            float map=width-Width, x=map+Width/2;
            center=map/2;
            scale=System.Math.Min(map/16.35f,720/12.26f);
            Fill(map,0,Width,720,Ink);
            Fill(map,0,4,720,Amber);
            Fill(map+4,0,Width-4,83,Deep);
            Label(Title,x,41,33,Paper);
            Metric(Coins,g.coins,x-100,Amber);
            Metric(Lives,g.lives,x,Mint);
            Metric(Wave,System.Math.Min(g.turn+1,g.Count),x+100,Paper);
            for(int i=0;i<g.Count;i++)
                Fill(x-150+i*38,186,34,6,i<g.turn?Mint:i==g.turn?Amber:Slate);
            if(g.Ended)
            {
                Label(g.Won?Won:Lost,x,298,32,g.Won?Mint:Coral);
                Label(Health,x,389,23,Faint);
                Number(g.lives,x,450,43,Paper);
                Button(Action.Reset,Again,x,620,Amber,Deep);
                return;
            }
            if(help)
            {
                Label(HelpE,x,242,22,Amber); Label(HelpA,x,307,21,Paper);
                Label(Hint,x,356,21,Paper); Label(Intro,x,405,21,Coral);
                Label(HelpB,x,454,21,Mint); Label(HelpC,x,503,21,Paper);
                Label(HelpD,x,552,21,Paper);
                Button(Action.Close,Done,x,620,Amber,Deep);
                return;
            }
            for(int i=0;i<3;i++)
            {
                float u=center+Valley.X(i)*scale;
                bool danger=g.Attack(i)>g.DefenceAt(i);
                float y=360+1.53f*scale;
                float w=System.Math.Min(170,scale*4.05f);
                Tile(u-w/2,36,w,51,Deep);
                Label(Threat,u+w*.12f,61,20,Coral,w*.56f);
                Number(g.Attack(i),u-w*.29f,61,27,Coral);
                Tile(u-w/2-3,y-3,w+6,64,i==selected?Amber:Deep);
                Tile(u-w/2,y,w,58,Ink);
                Label(Power,u+w*.12f,y+28,21,Mint,w*.56f);
                Number(g.DefenceAt(i),u-w*.29f,y+28,28,Mint);
                if(danger) Fill(u-w*.32f,y+53,w*.64f,5,Coral);
                if(!busy) HitBox((Action)((int)Action.West+i),u-2.25f*scale,24,4.5f*scale,y+45);
            }
            Tile(18,635,123,62,Ink);
            Label(Info,79,666,21,Paper);
            if(!busy) HitBox(Action.Open,18,635,123,62);
            if(g.turn>0)
            {
                Tile(map-242,650,222,48,Deep);
                Label(g.lastLoss==0?Success:Failure,map-99,674,18,g.lastLoss==0?Mint:Coral,173);
                Number(g.lastLoss==0?4:2,map-218,674,22,Amber);
                Label(Coins,map-188,674,16,Amber);
            }
            Label(Select,x,224,19,Faint);
            Label(Towers[selected],x+65,280,29,Paper,165);
            Tile(x-147,258,114,44,Slate);
            Label(Rank,x-74,280,18,Paper);
            Number(g.ranks[selected],x-122,280,24,Amber);
            bool can=g.CanBuild(selected);
            bool max=g.ranks[selected]>=Defence.Limit;
            Button(can?Action.Build:Action.None,can?Upgrade:max?Full:Poor,x,326,can?Amber:Slate,can?Deep:Faint);
            if(can)
            {
                Number(g.Cost(selected),x-126,359,24,Ink);
                Label(Coins,x-86,359,16,Ink);
                Fill(x-59,339,2,40,ShadowLine);
            }
            bool here=g.guard==selected;
            Button(here?Action.None:Action.Move,here?Here:Send,x,414,here?Slate:Mint,here?Mint:Ink);
            Label(Tip,x,510,18,Faint);
            bool risk=false;
            for(int i=0;i<3;i++) risk |= g.Attack(i)>g.DefenceAt(i);
            Label(risk?Danger:Safe,x,564,22,risk?Coral:Mint);
            Label(Hint,x,596,17,Faint);
            Button(Action.Battle,busy?Wait:Fight,x,626,busy?Slate:0xb53f2c,Paper);
            if(busy) areas.Clear();
        }
        const int ShadowLine=0xc68a41;
    }
}
