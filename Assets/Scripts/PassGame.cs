using UnityEngine;

namespace Shahanshah
{
    public sealed class PassGame : MonoBehaviour
    {
        const string SaveKey="pass.v1";
        Defence game;
        readonly Valley board=new Valley(), units=new Valley();
        readonly Panel panel=new Panel();
        Texture2D text;
        Material paint;
        Mesh ground,army;
        Camera eye;
        int selected;
        bool help,busy;
        float start, factor;
        Rect safe;
        float width;

        void Awake()
        {
            Application.targetFrameRate=60;
            Screen.orientation=ScreenOrientation.LandscapeLeft;
            Input.multiTouchEnabled=false;
            game=new Defence();
            if(PlayerPrefs.HasKey(SaveKey))
            {
                try
                {
                    var loaded=JsonUtility.FromJson<Defence>(PlayerPrefs.GetString(SaveKey));
                    if(loaded!=null && loaded.Valid()) game=loaded;
                }
                catch(System.ArgumentException) { Debug.LogWarning("Invalid local campaign"); }
            }
            selected=game.guard;
            eye=gameObject.AddComponent<Camera>();
            eye.orthographic=true;
            eye.clearFlags=CameraClearFlags.SolidColor;
            eye.backgroundColor=Tint(0x102630);
            eye.transform.rotation=Quaternion.Euler(48,0,0);
            eye.transform.position=Vector3.up*.67f-eye.transform.forward*32;
            text=new Texture2D(2,2,TextureFormat.RGBA32,false);
            text.LoadImage(Resources.Load<TextAsset>("Persian").bytes,true);
            text.filterMode=FilterMode.Bilinear;
            paint=new Material(Resources.Load<Shader>("Sandstone"));
            ground=NewMesh("Citadel");
            army=NewMesh("Raiders");
            army.MarkDynamic();
            Refresh(false);
            Resize();
        }

        Mesh NewMesh(string title)
        {
            var obj=new GameObject(title);
            obj.AddComponent<MeshRenderer>().sharedMaterial=paint;
            var mesh=new Mesh {name=title};
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            return mesh;
        }
        static Color32 Tint(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        readonly System.Collections.Generic.List<Vector3> coords=new System.Collections.Generic.List<Vector3>();
        readonly System.Collections.Generic.List<Color32> colors=new System.Collections.Generic.List<Color32>();
        readonly System.Collections.Generic.List<int> indices=new System.Collections.Generic.List<int>();
        void Upload(Valley source,Mesh mesh)
        {
            mesh.Clear();
            if(source.vertices.Count==0) return;
            coords.Clear(); colors.Clear(); indices.Clear();
            foreach(var p in source.vertices)
            {
                indices.Add(coords.Count);
                coords.Add(new Vector3(p.x,p.y,p.z));
                colors.Add(Tint(p.rgb));
            }
            mesh.SetVertices(coords); mesh.SetColors(colors); mesh.SetTriangles(indices,0);
        }
        void Refresh(bool persist)
        {
            board.Build(game); Upload(board,ground);
            units.Soldiers(game,0); Upload(units,army);
            if(!persist) return;
            PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(game));
            PlayerPrefs.Save();
        }
        void Resize()
        {
            safe=Screen.safeArea;
            if(safe.width<1 || safe.height<1) safe=new Rect(0,0,Screen.width,Screen.height);
            factor=Mathf.Min(safe.height/720f,safe.width/1130f);
            width=Mathf.Min(1700,safe.width/factor);
            safe=new Rect(safe.center.x-width*factor/2,safe.center.y-360*factor,width*factor,720*factor);
            panel.Layout(game,selected,width,busy,help);
            eye.pixelRect=new Rect(safe.x,safe.y,(width-Panel.Width)*factor,720*factor);
            eye.orthographicSize=360/panel.scale;
        }
        void Update()
        {
            Resize();
            if(busy)
            {
                float p=(Time.unscaledTime-start)/1.8f;
                if(p>=1)
                {
                    game.Resolve(); busy=false; Refresh(true);
                }
                else { units.Soldiers(game,p); Upload(units,army); }
                return;
            }
            Vector2 point;
            if(Input.touchCount>0)
            {
                var finger=Input.GetTouch(0);
                if(finger.phase!=TouchPhase.Began) return;
                point=finger.position;
            }
            else if(Input.GetMouseButtonDown(0)) point=Input.mousePosition;
            else return;
            var cmd=panel.Hit((point.x-safe.x)/factor,(safe.yMax-point.y)/factor);
            switch(cmd)
            {
                case Panel.Action.Open: help=true; break;
                case Panel.Action.Close: help=false; break;
                case Panel.Action.West: case Panel.Action.Center: case Panel.Action.East:
                    selected=(int)cmd-(int)Panel.Action.West; break;
                case Panel.Action.Build: if(game.Build(selected)) Refresh(true); break;
                case Panel.Action.Move: if(game.Deploy(selected)) Refresh(true); break;
                case Panel.Action.Battle: start=Time.unscaledTime; busy=true; break;
                case Panel.Action.Reset: game=new Defence(); selected=0; Refresh(true); break;
            }
        }
        void OnGUI()
        {
            if(Event.current.type!=EventType.Repaint || factor<=0) return;
            foreach(var d in panel.paint)
            {
                var rect=new Rect(safe.x+d.x*factor,Screen.height-safe.yMax+d.y*factor,d.w*factor,d.h*factor);
                GUI.color=Tint(d.color);
                int[] a=d.glyph;
                if(a==null) GUI.DrawTexture(rect,Texture2D.whiteTexture);
                else GUI.DrawTextureWithTexCoords(rect,text,new Rect(a[0]/(float)text.width,
                    1-(a[1]+a[3])/(float)text.height,a[2]/(float)text.width,a[3]/(float)text.height));
            }
            GUI.color=Color.white;
        }
        void OnDestroy()
        {
            Destroy(ground); Destroy(army); Destroy(text); Destroy(paint);
        }
    }
}
