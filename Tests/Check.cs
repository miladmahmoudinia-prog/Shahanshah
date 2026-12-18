using System;
using Shahanshah;

// Run outside Unity with a C# compiler, or via the manual Android workflow.
class Check
{
    static int checks;
    static void Expect(bool condition)
    {
        checks++;
        if(!condition) throw new Exception("Failed check " + checks);
    }
    static void Main(string[] args)
    {
        var g=new Defence();
        var board=new Valley();
        var units=new Valley();
        board.Build(g);
        units.Soldiers(g,0);
        if(args.Length>0)
        {
            using(var f=new System.IO.BinaryWriter(System.IO.File.Create(args[0])))
                foreach(var m in new[]{board,units})
                    foreach(var p in m.vertices)
                    { f.Write(p.x); f.Write(p.y); f.Write(p.z); f.Write(p.rgb); }
        }
        Expect(g.Valid() && !g.Ended && !g.Won);
        Expect(!g.Deploy(-1) && !g.Deploy(3) && !g.Build(4));
        Expect(g.Build(1) && !g.Build(1) && g.coins==1);
        g.Deploy(2); g.Resolve();
        Expect(g.lastLoss==1 && g.lives==2 && g.coins==3);
        while(!g.Ended) g.Resolve();
        Expect(!g.Won && g.lives==0 && !g.Resolve() && !g.Build(0) && !g.Deploy(1));

        g=new Defence();
        int[] best={0,1,2,0,1,2,0,1};
        for(int w=0;w<g.Count;w++)
        {
            Expect(g.Deploy(best[w]));
            for(int i=0;i<3;i++)
                while(g.Attack(i)>g.DefenceAt(i)) Expect(g.Build(i));
            board.Build(g);
            Expect(board.vertices.Count>0 && board.vertices.Count<65535 && board.vertices.Count%3==0);
            for(int tick=0;tick<51;tick++)
            {
                units.Soldiers(g,tick/50f);
                Expect(units.vertices.Count<65535 && units.vertices.Count%3==0);
            }
            Expect(g.Resolve() && g.Valid() && g.lastLoss==0 && g.turn==w+1);
        }
        Expect(g.Won && g.lives==3 && !g.Resolve());
        g.ranks[0]=0; Expect(!g.Valid());
        g.ranks=null; Expect(!g.Valid());
        var hud=new Panel();
        foreach(int width in new[]{1130,1280,1440,1600,1700})
        {
            g=new Defence();
            hud.Layout(g,0,width,false,false);
            if(width==1280 && args.Length>0)
                using(var writer=new System.IO.StreamWriter(args[0]+".ui"))
                    foreach(var d in hud.paint)
                        writer.WriteLine("{0} {1} {2} {3} {4} {5}",d.x,d.y,d.w,d.h,d.color,
                            d.glyph==null?"-":string.Join(" ",d.glyph));
            for(int i=0;i<3;i++) Expect((int)hud.Hit(hud.center+Valley.X(i)*hud.scale,320)==i+1);
            Expect(hud.Hit(width-180,655)==Panel.Action.Battle);
            Expect(hud.Hit(width-180,350)==Panel.Action.Build);
            Expect(hud.Hit(width-180,450)==Panel.Action.None);
            hud.Layout(g,1,width,false,false);
            Expect(hud.Hit(width-180,450)==Panel.Action.Move);
            hud.Layout(g,1,width,true,false);
            Expect(hud.Hit(width-180,655)==Panel.Action.None);
            hud.Layout(g,1,width,false,true);
            Expect(hud.Hit(width-180,655)==Panel.Action.Close);
            for(int state=0;state<4;state++)
            {
                if(state==3) g.lives=0;
                hud.Layout(g,state%3,width,false,state==2);
                foreach(var d in hud.paint)
                    Expect(d.x>=0 && d.y>=0 && d.w>0 && d.h>0 && d.x+d.w<=width+.01f && d.y+d.h<=720.01f);
            }
        }
        var random=new Random(14);
        for(int run=0;run<1000;run++)
        {
            g=new Defence();
            while(!g.Ended)
            {
                for(int n=0;n<6;n++) g.Build(random.Next(3));
                g.Deploy(random.Next(3));
                Expect(g.Resolve() && g.Valid());
            }
            Expect(g.turn<=8 && g.lives>=0);
        }
        Console.WriteLine(checks+" assertions passed. Eight flawless defences are possible.");
    }
}
