using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace Orchard
{
    public sealed class OrchardGame : MonoBehaviour
    {
        public bool menu;
        Round round;
        Camera view;
        Transform apple, head;
        readonly List<Transform> parts = new List<Transform>();
        readonly Dictionary<string, Material> paints = new Dictionary<string, Material>();
        float timer, clock;
        Vector2? drag;
        const float Tick = .39f;
        const string Mint = "73FFBD", Ink = "0C1930", White = "F3FFFF";

        static Color Hue(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }

        Transform Shape(Transform parent, string name, Vector3 pos, Vector3 size,
                        string color, PrimitiveType type = PrimitiveType.Cube)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            Destroy(obj.GetComponent<Collider>());
            var t = obj.transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localScale = size;
            var renderer = obj.GetComponent<Renderer>();
            if (!paints.TryGetValue(color, out var paint))
            {
                paint = new Material(renderer.sharedMaterial);
                paint.color = Hue(color);
                paint.SetFloat("_Glossiness", .22f);
                paints.Add(color, paint);
            }
            renderer.sharedMaterial = paint;
            return t;
        }

        void OnDestroy()
        {
            foreach (var paint in paints.Values) Destroy(paint);
        }

        Transform Ball(Transform parent, string name, Vector3 pos, Vector3 scale, string color)
            => Shape(parent, name, pos, scale, color, PrimitiveType.Sphere);

        void Start()
        {
            Application.targetFrameRate = 60;
            view = new GameObject("Camera").AddComponent<Camera>();
            view.orthographic = true;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Hue(Ink);
            view.transform.rotation = Quaternion.Euler(45, 0, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.69f,.73f,.84f);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(55,-32,0);
            sun.intensity = 1.05f;
            sun.shadows = LightShadows.Soft;
            sun.shadowBias = .025f;
            round = new Round(new System.Random());
            timer = 1.4f;
            Board();
            apple = Ball(transform,"Apple",Vector3.zero, new Vector3(.69f,.66f,.69f),"FF344A");
            Shape(apple,"Stem",new Vector3(0,.52f,0),new Vector3(.09f,.3f,.09f),"60311C")
                .localRotation = Quaternion.Euler(0,0,-12);
            Ball(apple,"Leaf",new Vector3(.2f,.64f,0),new Vector3(.45f,.13f,.24f),"90F83D")
                .localRotation = Quaternion.Euler(0,0,24);
            Ball(apple,"Shine",new Vector3(-.2f,.29f,-.33f),new Vector3(.12f,.16f,.1f),"FFF3C8");
            Sync();
            Frame();
        }

        void Frame()
        {
            bool wide = menu && view.aspect > 1.25f;
            view.orthographicSize = Mathf.Max(menu ? (wide ? 4.2f : 5.5f) : 3.95f,
                                             (wide ? 6.7f : 3.85f)/view.aspect);
            view.transform.position = -view.transform.forward * 14 +
                Vector3.right * (wide ? -view.orthographicSize * view.aspect * .39f : 0) +
                view.transform.up * (menu && !wide ? -2.35f : .18f);
        }

        void Board()
        {
            Shape(transform,"Plinth",new Vector3(0,-.37f,0),new Vector3(6.7f,.58f,6.7f),"213960");
            Shape(transform,"Trim",new Vector3(0,-.53f,0),new Vector3(6.72f,.06f,6.72f),"42CBE2");
            for (int i=0;i<36;i++)
                Shape(transform,"Tile",Cell(i,-.08f),new Vector3(.985f,.16f,.985f),
                      (i+i/6)%2==0 ? "427092" : "386384");
            foreach (int side in new[]{-1,1})
            {
                for (int i=0;i<6;i++)
                {
                    Shape(transform,"Wall",new Vector3(i-2.5f,.07f,side*3.17f),
                          new Vector3(.98f,.38f,.31f),"859CCC");
                    if (i!=Round.Gate)
                        Shape(transform,"Wall",new Vector3(side*3.17f,.11f,i-2.5f),
                              new Vector3(.31f,.46f,.98f),"859CCC");
                }
                foreach (int end in new[]{-1,1})
                {
                    Shape(transform,"Corner",new Vector3(side*3.17f,.19f,end*3.17f),
                          new Vector3(.35f,.64f,.35f),"B9CCEF");
                    Shape(transform,"Gate",new Vector3(side*3.16f,.43f,-.5f+end*.47f),
                          new Vector3(.32f,1.04f,.11f),"FFAF22");
                }
                Shape(transform,"Arch",new Vector3(side*3.16f,.95f,-.5f),
                      new Vector3(.32f,.11f,1.05f),"FFDC59");
                for(int j=0;j<3;j++)
                    Shape(transform,"Threshold",new Vector3(side*(2.83f+j*.14f),.015f,-.5f),
                          new Vector3(.08f,.03f,.78f),"FFCE48");
            }
        }

        static Vector3 Cell(int i,float y) => new Vector3(i%6-2.5f,y,i/6-2.5f);

        void Sync()
        {
            while(parts.Count < round.Body.Count)
            {
                int i = parts.Count;
                var part = Ball(transform,i==0?"Head":"Body",Vector3.zero,
                    new Vector3(.94f,.82f,.94f),i==0?"ABFF49":i%2==0?"32D78A":"65F866");
                parts.Add(part);
                if(i!=0) continue;
                head = part;
                foreach(int s in new[]{-1,1})
                {
                    Ball(head,"Eye",new Vector3(s*.23f,.33f,.21f),Vector3.one*.32f,White);
                    Ball(head,"Pupil",new Vector3(s*.23f,.44f,.284f),Vector3.one*.17f,Ink);
                }
            }
            for(int i=0;i<parts.Count;i++)
                parts[i].position = Cell(round.Body[i],.4f);
            head.forward = new Vector3(round.Direction%6,0,round.Direction/6);
            apple.gameObject.SetActive(round.Fruit>=0);
            apple.position = Cell(menu?16:round.Fruit,.44f);
        }

        void Update()
        {
            Frame();
            if(round.Status!=State.Playing) return;
            clock += Time.deltaTime;
            apple.position = Cell(menu?16:round.Fruit,.46f+.06f*Mathf.Sin(clock*4));
            if(menu) return;
            if(Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.UpArrow)) round.Turn(Round.North);
            if(Input.GetKeyDown(KeyCode.S)||Input.GetKeyDown(KeyCode.DownArrow)) round.Turn(Round.South);
            if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow)) round.Turn(Round.West);
            if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow)) round.Turn(Round.East);
            if(Input.GetMouseButtonDown(0)) drag = Input.mousePosition;
            if(Input.GetMouseButtonUp(0) && drag.HasValue)
            {
                Vector2 d = (Vector2)Input.mousePosition - drag.Value;
                drag = null;
                if(d.magnitude >= 15) round.Turn(Mathf.Abs(d.x)>Mathf.Abs(d.y)
                    ? (d.x>0?Round.East:Round.West) : (d.y>0?Round.North:Round.South));
            }
            timer -= Time.deltaTime;
            if(timer<=0)
            {
                timer += Tick;
                round.Step();
                Sync();
            }
        }

        static void Box(Rect r, Color c)
        {
            GUI.color=c;
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }

        static void Label(Rect r,string text,int size,string color)
        {
            var style = new GUIStyle(GUI.skin.label);
            style.alignment=TextAnchor.MiddleCenter;
            style.fontSize=size;
            style.fontStyle=FontStyle.Bold;
            style.normal.textColor=Hue(color);
            GUI.Label(r,text,style);
        }

        static bool Button(float x,float y,string text,bool primary)
        {
            var rect=new Rect(x-125,y,250,55);
            bool hover=rect.Contains(Event.current.mousePosition);
            Box(rect,Hue(primary?(hover?"BDFFDF":Mint):(hover?"36547B":"243957")));
            Label(rect,text,24,primary?Ink:White);
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }

        void OnGUI()
        {
            float scale=Mathf.Min(Screen.height/720f,Screen.width/520f);
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            float w=Screen.width/scale,h=Screen.height/scale,x=w/2;
            string progress=$"Фрукты: {round.Score}/{Round.Target}";
            if(menu)
            {
                bool wide=view.aspect>1.25f;
                if(wide) x=w*.19f;
                float y=wide?h/2-145:h-314;
                if(!wide) Box(new Rect(0,y,w,314),Hue(Ink));
                Label(new Rect(x-180,y,360,80),"ЗМЕЙКА",61,Mint);
                Label(new Rect(x-180,y+76,360,38),"Собери 15 фруктов",22,White);
                if(Button(x,y+143,"Играть",true)) SceneManager.LoadScene(1);
                if(Button(x,y+211,"Выйти",false))
                {
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying=false;
#else
                    Application.Quit();
#endif
                }
                return;
            }
            if(round.Status==State.Playing)
            {
                Label(new Rect(0,8,w,55),progress,30,Mint);
                Label(new Rect(0,h-51,w,42),"WASD   /   Стрелки   /   Свайп мышью",19,"ADC9EF");
                return;
            }
            Box(new Rect(0,0,w,h),new Color(.01f,.03f,.09f,.74f));
            Box(new Rect(x-185,h/2-170,370,340),Hue(Ink));
            bool won=round.Status==State.Won;
            Label(new Rect(x-180,h/2-146,360,64),won?"Победа!":"Поражение",43,won?Mint:"FF8291");
            Label(new Rect(x-180,h/2-80,360,44),progress,23,White);
            if(Button(x,h/2-5,"Заново",true)) SceneManager.LoadScene(1);
            if(Button(x,h/2+63,"В меню",false)) SceneManager.LoadScene(0);
        }
    }
}
