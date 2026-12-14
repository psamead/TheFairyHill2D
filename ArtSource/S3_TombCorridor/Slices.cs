// Run with Unity CLI run_script --file ArtSource/S3_TombCorridor/Slices.cs --entry Slices.Bake.
// Coordinates are from the R04 inspection view, top down. Originals remain outside Assets.
using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

public static class Slices
{
    const string Source = "ArtSource/S3_TombCorridor/";
    const string Output = "Assets/_Project/Art/Backgrounds/S3_TombCorridor/";
    static Texture2D Read(string name)
    {
        Texture2D t = new Texture2D(2,2);
        if (!t.LoadImage(File.ReadAllBytes(Source+"S3_"+name+"_download_v1.png"))) throw new IOException(name);
        return t;
    }

    static void Save(string name, int width, int height, Func<float,float,Color> sample)
    {
        var image = new Texture2D(width,height,TextureFormat.RGBA32,false);
        var pixels = new Color32[width*height];
        for (int y=0; y<height; y++)
            for (int x=0; x<width; x++)
                pixels[(height-1-y)*width+x] = sample((x+.5f)/width,(y+.5f)/height);
        image.SetPixels32(pixels);
        File.WriteAllBytes((name.StartsWith("Floor")?"Temp/S3/":Output)+name+".png",image.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(image);
    }

    static readonly Color Dark = new Color32(6,12,19,255);
    static Color Stone(Color c,float k) => Color.Lerp(Dark,c,k);
    static float Ease(float a,float b,float x) => SmoothStep(0,1,InverseLerp(a,b,x));

    public static string Bake()
    {
        Directory.CreateDirectory(Output);
        Directory.CreateDirectory("Temp/S3");
        var warm = Read("L2_wall_r01_U3");
        var cold = Read("L2_wall_r01_U1");
        Save("Wall",4032,1512,(u,v)=>{
            float sy=1-(110+v*2856)/2560;
            var c=Color.Lerp(warm.GetPixelBilinear(u,sy),cold.GetPixelBilinear(u,sy),Ease(.3875f,.567f,u));
            return Stone(c,.86f*(1-Ease(.65f,.815f,v)));
        });
        Save("Slab",304,1072,(u,v)=>Stone(warm.GetPixelBilinear(.6f+.14f*u,.78f-.59f*v),.57f));
        UnityEngine.Object.DestroyImmediate(warm);
        UnityEngine.Object.DestroyImmediate(cold);

        var post=Read("gate_frame_r01_U3");
        var mask = new Vector2[]{new(174,75),new(287,93),new(344,99),new(362,109),new(389,110),
            new(406,119),new(404,164),new(367,191),new(341,192),new(358,204),new(366,344),
            new(385,421),new(378,437),new(392,570),new(381,596),new(267,596),new(272,464),
            new(257,203),new(271,190),new(174,183)};
        Save("Lintel",470,1042,(u,v)=>{
            float x=174+235*u,y=75+521*v;
            bool inside=false;
            for(int i=0,j=mask.Length-1;i<mask.Length;j=i++)
            {
                var a=mask[i];var b=mask[j];
                if ((a.y>y)!=(b.y>y) && x<(b.x-a.x)*(y-a.y)/(b.y-a.y)+a.x) inside=!inside;
            }
            return inside ? Stone(post.GetPixelBilinear(x/448,1-y/672),.78f) : Color.clear;
        });
        UnityEngine.Object.DestroyImmediate(post);
        Floor(3,new[]{2,63,54,66,133,66,165,71,242,65,320,70,405,68,542,66,568,67,689,61,840,56,884,54,969,46,998,45});
        Floor(4,new[]{2,53,67,52,115,56,210,55,310,52,412,53,525,51,650,50,750,46,843,42,878,42,897,45,998,40});
        var layout=JsonUtility.FromJson<Layout>(File.ReadAllText("Assets/_Project/Data/Layouts/S3_TombCorridor_layout_r01.json"));
        var shortStone=ReadStrip(3);
        var longStone=ReadStrip(4);
        for(int half=0;half<2;half++)
        {
            Save("Road"+half,3840,680,(u,v)=>{
                float x=(half+u)*19.2f;
                foreach(var span in layout.course)
                {
                    if(x>=span.y) continue;
                    float depth=3.4f*v-.7f+Lerp(span.z,span.w,InverseLerp(span.x,span.y,x));
                    if(depth<0) return Color.clear;
                    if(span.z < -1) return Dark;
                    bool deep=x>=20.6f;
                    float h=depth/(deep?2.05f:1.43f);
                    if(h>=1) return Dark;
                    float s=deep?(x-20.6f)/17.8f:Repeat(x/8.8f,1);
                    var color=(deep?longStone:shortStone).GetPixelBilinear(s,1-h);
                    float edge=Min(x-span.x,span.y-x);
                    if(span.x==5||span.x==26||span.x==29.5f) edge=span.y-x;
                    if(span.y==5||span.y==26||span.y==29.5f) edge=x-span.x;
                    color=Stone(color,.38f+.62f*Ease(0,.23f,edge));
                    return Color.Lerp(color,deep?new Color(.74f,.87f,.86f):new Color(1,.84f,.58f),
                        (1-Ease(.006f,.028f,depth))*(edge<.21f?.95f:.36f));
                }
                return Dark;
            });
        }
        UnityEngine.Object.DestroyImmediate(shortStone);
        UnityEngine.Object.DestroyImmediate(longStone);
        Save("Glow",256,256,(u,v)=>new Color(1,1,1,Pow(Clamp01(1-2*Vector2.Distance(new Vector2(u,v),Vector2.one*.5f)),2.6f)));
        Save("Beam",512,1024,(u,v)=>{
            float a=Abs((u-.15f-v*.53f)/(.11f+.2f*v));
            float haze=.34f*Exp(-a*a)+.15f*(1-Ease(.78f,1,a));
            return new Color(1,.81f,.48f, Clamp01((haze+(v<.007f && a<1?1:0))*Pow(1-v,1.18f)));
        });
        Save("Wisp",160,320,(u,v)=>{
            float offset=(u-.5f-.13f*Sin(8*v)*(1-v));
            float a=Abs(offset)/(.005f+.325f*Sin(PI*Pow(v,1.75f)));
            return new Color(1,1,1,1-Ease(.32f,1.04f,a));
        });
        return "Wrote wall, lintel, slab and floor strips";
    }

    [Serializable] class Layout { public Vector4[] course = null; }
    static Texture2D ReadStrip(int i)
    {
        var texture=new Texture2D(2,2);
        texture.LoadImage(File.ReadAllBytes("Temp/S3/Floor"+i+".png"));
        File.Delete("Temp/S3/Floor"+i+".png");
        return texture;
    }

    static void Floor(int number,int[] cut)
    {
        var src=Read("L3_floor_r01_U"+number);
        // Flatten the sampled upper stone seam. The builder slopes each segment from the same data as physics.
        Save("Floor"+number,4096,512,(u,v)=>{
            float x=3+994*u;
            int i=2;
            while(cut[i]<x) i+=2;
            float y=Lerp(cut[i-1],cut[i+1],InverseLerp(cut[i-2],cut[i],x))+3;
            y+=v*(number==3?89:135);
            var c=src.GetPixelBilinear(x/1000,1-y*src.width/(1000f*src.height));
            if(number==4) c*=new Color(.66f,.86f,1);
            return Stone(c,(1-Ease(.18f,1,v))*.94f);
        });
        UnityEngine.Object.DestroyImmediate(src);
    }
}
