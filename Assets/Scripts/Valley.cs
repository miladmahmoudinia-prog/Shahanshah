using System;
using System.Collections.Generic;

namespace Shahanshah
{
    // Baked face colours keep the low-poly diorama independent of lights and textures.
    public sealed class Valley
    {
        public struct Point
        {
            public float x, y, z;
            public int rgb;
            public Point(float x, float y, float z, int color)
            { this.x=x; this.y=y; this.z=z; rgb=color; }
        }
        public readonly List<Point> vertices = new List<Point>();
        const int Gold=0xffb837, Turquoise=0x168284, Blue=0x154461, Brick=0xbe5234;
        const int Sand=0xffdb94, Stone=0xeaa569, Shadow=0xad704e, Dark=0x442d37;
        const float Tau = (float)(Math.PI*2);
        public static float X(int i) => (i-1)*4.65f;
        static int Shade(int c, float f)
        {
            return ((int)(((c>>16)&255)*f)<<16) | ((int)(((c>>8)&255)*f)<<8) | (int)((c&255)*f);
        }
        void Quad(Point a, Point b, Point c, Point d)
        {
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            vertices.Add(a); vertices.Add(c); vertices.Add(d);
        }
        // Circular frusta with an optional elliptical footprint. The base is always hidden.
        void Ring(float x,float y,float z,float r,float top,float h,int color,int n=8,float ratio=1)
        {
            for(int i=0;i<n;i++)
            {
                float a=Tau*(i-.5f)/n,b=Tau*(i+.5f)/n;
                float u=(float)Math.Sin(a),v=(float)-Math.Cos(a);
                float s=(float)Math.Sin(b),t=(float)-Math.Cos(b);
                int side=Shade(color, .75f-.19f*(u+s)/2+.05f*(v+t)/2);
                Quad(new Point(x+r*u,y,z+r*v*ratio,side),new Point(x+r*s,y,z+r*t*ratio,side),
                     new Point(x+top*s,y+h,z+top*t*ratio,side),new Point(x+top*u,y+h,z+top*v*ratio,side));
                if(top<=0) continue;
                vertices.Add(new Point(x,y+h,z,color));
                vertices.Add(new Point(x+top*u,y+h,z+top*v*ratio,color));
                vertices.Add(new Point(x+top*s,y+h,z+top*t*ratio,color));
            }
        }
        void Box(float x,float y,float z,float w,float h,float d,int color)
        {
            float l=x-w/2, r=x+w/2, f=z-d/2, b=z+d/2, a=y+h;
            int front=Shade(color,.77f), right=Shade(color,.57f);
            Quad(new Point(l,a,f,color),new Point(l,a,b,color),new Point(r,a,b,color),new Point(r,a,f,color));
            Quad(new Point(l,y,f,front),new Point(r,y,f,front),new Point(r,a,f,front),new Point(l,a,f,front));
            Quad(new Point(r,y,f,right),new Point(r,y,b,right),new Point(r,a,b,right),new Point(r,a,f,right));
            Quad(new Point(l,y,f,front),new Point(l,y,b,front),new Point(l,a,b,front),new Point(l,a,f,front));
        }
        void Cypress(float x,float z,float h)
        {
            Ring(x+.13f*h,.009f,z-.15f*h,.27f*h,.27f*h,.004f,0xb38a51,7,1.3f);
            Box(x,0,z,.12f,h*.43f,.12f,Shadow);
            Ring(x,h*.17f,z,.13f*h,.19f*h,.25f*h,0x125447,7);
            Ring(x,h*.42f,z,.2f*h,0,h*.66f,0x248261,7);
        }
        void Banner(float x,float y,float z,int color)
        {
            Box(x,y,z,.045f,.84f,.045f,Dark);
            Ring(x,y+.8f,z,.085f,0,.17f,Gold);
            Box(x+.26f,y+.43f,z,.52f,.35f,.04f,color);
            Box(x+.27f,y+.53f,z-.026f,.14f,.14f,.03f,0xffe6a1);
            Box(x+.55f,y+.39f,z,.13f,.36f,.04f,color);
        }
        void Palace()
        {
            const float z=-5.3f;
            Box(.22f,.01f,z-.15f,4.6f,.024f,2.4f,Shadow);
            for(int i=0;i<3;i++) Box(0,.15f*i,z,4.4f-i*.3f,.16f,2.2f-i*.18f,Sand);
            Box(0,.45f,z,3.54f,1,1.57f,Stone);
            for(int i=-3;i<=3;i++)
            {
                float x=i*.51f;
                Box(x,.46f,z-.8f,.34f,.78f,.11f,Dark);
                Ring(x-.24f,.46f,z-.91f,.1f,.087f,.87f,Sand);
                Box(x-.24f,1.28f,z-.91f,.23f,.16f,.22f,Gold);
            }
            Box(0,1.42f,z,3.86f,.24f,2.07f,Turquoise);
            Box(0,1.66f,z,3.93f,.08f,2.12f,Gold);
            for(int i=-1;i<=1;i++)
            {
                float r=i==0?.84f:.44f,x=i*1.35f;
                Ring(x,1.74f,z,r,r,.24f,Sand,12);
                Ring(x,1.98f,z,r,r*.79f,.43f*r,Turquoise,12);
                Ring(x,1.98f+.43f*r,z,r*.8f,0,.67f*r,0x2fbeb1,12);
                Ring(x,1.98f+1.04f*r,z,.11f,0,.34f,Gold);
            }
            Banner(-1.78f,1.75f,z-.86f,Brick);
            Banner(1.78f,1.75f,z-.86f,Brick);
        }
        void Tower(float x,int level,bool active)
        {
            float height=.83f+.24f*level;
            int trim=active?0x13c6b0:Blue;
            Ring(x+.24f,.02f,-.21f,1.29f,1.29f,.015f,Shadow);
            Ring(x,.04f,0,1.25f,1.19f,.1f,active?Gold:Stone);
            Ring(x,.14f,0,1.12f,.85f,height,Sand);
            Box(x,.15f,-.965f,.48f,.65f,.14f,Dark);
            for(int i=1;i<level;i++) Ring(x,.55f+i*.21f,0,1.04f,1.02f,.075f,Brick);
            Ring(x,height+.14f,0,1.01f,1.09f,.23f,trim);
            Ring(x,height+.37f,0,1.11f,1.11f,.13f,Sand);
            for(int j=0;j<12;j++)
            {
                float a=Tau*j/12;
                Box(x+.91f*(float)Math.Sin(a),height+.49f,.91f*(float)Math.Cos(a),.28f,.24f,.28f,Sand);
            }
            Ring(x,height+.51f,0,.57f,.55f,.29f,Stone);
            Ring(x,height+.8f,0,.73f,0,.51f,trim);
            Banner(x,height+1.22f,0,active?Gold:Brick);
        }
        public void Build(Defence state)
        {
            vertices.Clear();
            var rand=new Random(41);
            Box(0,-.7f,0,90,.7f,70,0xe9b86e);
            for(int i=0;i<260;i++)
            {
                float x=(float)rand.NextDouble()*21-10.5f,z=(float)rand.NextDouble()*17-8.5f;
                float r=.08f+(float)rand.NextDouble()*.57f;
                Ring(x,0,z,r,r,.002f+i*.000016f,i%2==0?0xe2a961:0xf4c47d,6,.47f);
            }
            for(int i=-13;i<=13;i++)
            {
                float h=.7f+(float)rand.NextDouble()*1.25f;
                Ring(i,0,8.15f,h,.65f,h,0xd78c5d,6);
                Ring(i,h,8.15f,.65f,.42f,.17f,Stone,6);
            }
            for(int i=-8;i<=8;i++)
            {
                float x=i*1.36f;
                float z=2.36f+.24f*(float)Math.Sin(x);
                Box(x,.007f,z,1.4f,.013f,1.9f,0xb97e50);
                Box(x,.021f,z,1.4f,.007f,1.63f,0x58dac2);
                Box(x,.029f,z,1.4f,.007f,1.37f,0x199eaa);
                Box(x+.17f,.037f,z+.31f,.61f,.009f,.056f,0x90efe4);
                Box(x-.2f,.037f,z-.37f,.29f,.009f,.066f,0x90efe4);
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                for(int j=0;j<22;j++)
                {
                    float x=sign*(6.55f+(float)rand.NextDouble()*3);
                    float z=(float)rand.NextDouble()*15-8;
                    if(z<1.4f||(z>3.7f&&z<6.2f)) Cypress(x,z,.85f+(float)rand.NextDouble()*1.5f);
                }
                for(int j=0;j<4;j++) Cypress(sign*(2+j*.24f),3.7f+j*.52f,1.05f+.25f*(j%3));
                Box(sign*4.8f,.02f,-5.2f,3.53f,.07f,2.9f,0x729049);
                for(int j=0;j<7;j++)
                    Box(sign*4.8f,.1f,-4.04f-j*.383f,3.28f,.16f,.24f,j<4?0xbbbe4a:0xe9be3f);
                for(int j=0;j<4;j++) Cypress(sign*2.7f,-3.85f-.78f*j,1.61f-.19f*j);
                Box(sign*2.35f,0,0,3.12f,.72f,.41f,Stone);
                Box(sign*2.35f,.72f,0,3.15f,.08f,.48f,Sand);
                for(int j=0;j<7;j++) Box(sign*(1.1f+.4f*j),.8f,0,.25f,.2f,.4f,Sand);
            }
            Palace();
            for(int i=0;i<3;i++)
            {
                float x=X(i);
                Box(x,.012f,4.41f,1.64f,.007f,4.3f,0xf5d58e);
                for(int j=0;j<11;j++) Box(x,.06f,1.07f+j*.26f,1.65f,.11f,.227f,0xb8653f);
                for(int s=-1;s<=1;s+=2) Box(x+.74f*s,.17f,2.38f,.085f,.18f,2.79f,Shadow);
                Tower(x,state.ranks[i],state.guard==i);
            }
        }
        public void Soldiers(Defence state,float progress)
        {
            vertices.Clear();
            if(state.Ended) return;
            for(int i=0;i<3;i++)
            {
                bool breach=state.Attack(i)>state.DefenceAt(i);
                for(int j=0;j<state.Attack(i);j++)
                {
                    if(!breach && progress>.71f+j*.034f) continue;
                    float t=Math.Min(1,progress*1.42f);
                    float x=X(i)+(j%3-1)*.48f+(state.Attack(i)==1?.48f:0);
                    float z=4.37f+j/3*.66f-t*3.13f;
                    if(breach && progress>.7f) z-=(progress-.7f)*12;
                    float y=.36f+.055f*(float)Math.Sin(t*46+j);
                    Ring(x,.2f,z,.22f,.22f,.01f,Shadow,6);
                    Ring(x,y-.13f,z,.22f,.13f,.41f,0xc73131,6);
                    Ring(x,y+.28f,z,.16f,.15f,.19f,Sand,6);
                    Ring(x,y+.48f,z,.21f,0,.19f,Brick,6);
                    Box(x+.2f,y,z,.045f,.94f,.045f,Dark);
                    Box(x-.06f,y,z-.19f,.27f,.36f,.065f,0xee4f30);
                    Box(x-.06f,y+.11f,z-.24f,.1f,.13f,.03f,Gold);
                }
                if(progress>.23f && progress<.75f)
                {
                    float p=(progress-.23f)/.52f;
                    for(int j=0;j<state.DefenceAt(i);j++)
                        Ring(X(i)+.29f*(j-1),1.8f+1.5f*(float)Math.Sin(p*Math.PI)-p,1.7f*p,.079f,0,.2f,Gold,5);
                }
            }
        }
    }
}
