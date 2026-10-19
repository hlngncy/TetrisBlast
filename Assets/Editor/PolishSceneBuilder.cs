using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class PolishSceneBuilder
{
    const string Art="Assets/Visuals/Polished";
    static TMP_FontAsset font;
    static Sprite panel, block, empty, background;
    static Color Ink=C("101D2C"), Card=C("182A3B"), Muted=C("8CA5B9"), Text=C("EAF2EF"), Mint=C("70E0C3");
    static Color C(string value) { ColorUtility.TryParseHtmlString("#"+value,out var c);return c; }
    static T Find<T>() where T:Object => Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
    static T Ref<T>(Object o,string name) where T:Object => (T)new SerializedObject(o).FindProperty(name).objectReferenceValue;
    static void Set(Object o,string name,Object value) {var so=new SerializedObject(o);so.FindProperty(name).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
    static void Rect(Transform t,Transform parent,float x,float y,float w,float h)
    {
        t.SetParent(parent,false); var r=(RectTransform)t;
        r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);
        r.anchoredPosition=new Vector2(x,y); r.sizeDelta=new Vector2(w,h);r.localScale=Vector3.one;r.localRotation=Quaternion.identity;
    }
    static Image Box(string name,Transform parent,float x,float y,float w,float h,Color color,Sprite sprite=null)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        Rect(go.transform,parent,x,y,w,h);var image=go.GetComponent<Image>();image.sprite=sprite??panel;image.type=Image.Type.Sliced;image.color=color;image.raycastTarget=false;return image;
    }
    static TMP_Text Label(string name,Transform parent,string value,float x,float y,float w,float h,float size,Color color)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer));Rect(go.transform,parent,x,y,w,h);
        var t=go.AddComponent<TextMeshProUGUI>();Style(t,size,color);t.text=value;return t;
    }
    static void Style(TMP_Text t,float size,Color color)
    {
        t.enabled=true;t.font=font;t.fontSharedMaterial=font.material;t.fontSize=size;t.enableAutoSizing=false;
        t.color=color;t.fontStyle=FontStyles.Normal;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;
        t.enableWordWrapping=false;t.overflowMode=TextOverflowModes.Overflow;t.characterSpacing=0;
    }
    static TMP_Text Button(Button b,Transform parent,string text,float x,float y,float w,float h,bool primary=false)
    {
        b.gameObject.SetActive(true);Rect(b.transform,parent,x,y,w,h);
        foreach(var img in b.GetComponentsInChildren<Image>(true)) {img.color=Color.clear;img.raycastTarget=false;}
        foreach(var t in b.GetComponentsInChildren<TMP_Text>(true)) t.enabled=false;
        var image=b.GetComponent<Image>();if(image==null)image=b.gameObject.AddComponent<Image>();
        image.enabled=true;image.sprite=panel;image.type=Image.Type.Sliced;image.color=primary?Mint:Card;image.raycastTarget=true;
        b.targetGraphic=image; b.transition=Selectable.Transition.ColorTint;
        var colors=ColorBlock.defaultColorBlock;colors.highlightedColor=new Color(.9f,1,1);colors.pressedColor=new Color(.75f,.85f,.85f);colors.disabledColor=new Color(.4f,.45f,.5f);colors.fadeDuration=.12f;b.colors=colors;
        if(b.GetComponent<ButtonFeel>()==null)b.gameObject.AddComponent<ButtonFeel>();
        return Label("PolishLabel",b.transform,text,0,0,w-30,h,primary?38:27,primary?Ink:Text);
    }
    static Button NewButton(string name,Transform parent,string text,float x,float y,float w,float h,bool primary=false)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(Button));
        var b=go.GetComponent<Button>();Button(b,parent,text,x,y,w,h,primary);return b;
    }
    public static void Apply()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        if (GameObject.Find("PolishedFrame") != null)
        {
            Debug.Log("Scene is already polished. Edit the existing layout rather than adding another frame.");
            return;
        }
        Directory.CreateDirectory(Art);GenerateArt();
        font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var canvas=GameObject.FindGameObjectWithTag("Canvas").GetComponent<Canvas>();
        var scoreUI=Find<ScoreUI>();var sound=Find<SoundManager>();var shuffle=Find<ShuffleManager>();var bomb=Find<BombManager>();
        var board=Find<BoardView>();var tray=Find<PieceTray>();var start=Find<StartPanel>();var over=Find<GameOverPanel>();var feedback=Find<UIFeedbackManager>();
        var scoreText=Ref<TMP_Text>(scoreUI,"scoreText");var bestText=Ref<TMP_Text>(scoreUI,"highScoreText");
        var shuffleButton=Ref<Button>(shuffle,"shuffleButton");var shuffleCount=Ref<TMP_Text>(shuffle,"remainingShuffleText");var bombCount=Ref<TMP_Text>(bomb,"bombCountText");
        var soundButton=Ref<Image>(sound,"soundButtonImage").GetComponent<Button>();
        if(soundButton==null)soundButton=Ref<Image>(sound,"soundButtonImage").GetComponentInParent<Button>();
        var play=start.GetComponentInChildren<Button>(true);var retry=over.GetComponentInChildren<Button>(true);
        foreach(var graphic in canvas.GetComponentsInChildren<Graphic>(true)) {graphic.raycastTarget=false;if(graphic is Image image)image.color=Color.clear;if(graphic is TMP_Text tmp)tmp.enabled=false;}
        foreach(var b in canvas.GetComponentsInChildren<Button>(true))b.gameObject.SetActive(false);
        foreach(var pulse in canvas.GetComponentsInChildren<ScaleUpAndDown>(true))Object.DestroyImmediate(pulse);
        foreach(var fitterToRemove in canvas.GetComponentsInChildren<AspectRatioFitter>(true))Object.DestroyImmediate(fitterToRemove);
        foreach(var fitterToRemove in canvas.GetComponentsInChildren<ContentSizeFitter>(true))Object.DestroyImmediate(fitterToRemove);
        var frame=new GameObject("PolishedFrame",typeof(RectTransform)).GetComponent<RectTransform>();Rect(frame,canvas.transform,0,0,1080,1920);
        var layout=canvas.GetComponent<PolishLayout>();if(layout==null)layout=canvas.gameObject.AddComponent<PolishLayout>();layout.content=frame;
        var backdrop=Box("Atmosphere",canvas.transform,0,0,1080,1920,Color.white,background);var br=backdrop.rectTransform;br.anchorMin=Vector2.zero;br.anchorMax=Vector2.one;br.sizeDelta=Vector2.zero;backdrop.type=Image.Type.Simple;backdrop.transform.SetAsFirstSibling();
        var ingame=board.transform.parent;Rect(ingame,frame,0,0,1080,1920);
        Box("BoardShadow",ingame,0,50,1030,1030,new Color(0,0,0,.23f)).transform.SetAsFirstSibling();
        Box("BoardRim",ingame,0,60,1010,1010,C("284355")).transform.SetSiblingIndex(1);
        Rect(board.transform,ingame,0,60,990,990);var boardImage=board.GetComponent<Image>();boardImage.sprite=panel;boardImage.type=Image.Type.Sliced;boardImage.color=C("132333");
        var grid=board.GetComponent<GridLayoutGroup>();grid.padding=new RectOffset(20,20,20,20);grid.cellSize=new Vector2(110,110);grid.spacing=new Vector2(10,10);
        var fitter=board.GetComponent<ContentSizeFitter>();if(fitter!=null)Object.DestroyImmediate(fitter);
        Label("Wordmark",ingame,"TETRIS <color=#70E0C3>BLAST</color>",0,830,850,60,40,Text).characterSpacing=5;
        Box("ScoreCard",ingame,-245,710,480,140,Card);
        Box("BestCard",ingame,245,710,480,140,Card);
        Label("ScoreCaption",ingame,"SCORE",-245,752,430,30,20,Muted).characterSpacing=4;
        Label("BestCaption",ingame,"PERSONAL BEST",245,752,430,30,20,Muted).characterSpacing=4;
        Rect(scoreText.transform,ingame,-245,688,430,80);Style(scoreText,76,Text);
        Rect(bestText.transform,ingame,245,688,430,80);Style(bestText,76,Mint);
        Rect(tray.transform,ingame,0,-630,990,300);var trayImage=tray.GetComponent<Image>();trayImage.sprite=panel;trayImage.type=Image.Type.Sliced;trayImage.color=new Color(.09f,.16f,.22f,.7f);
        var so=new SerializedObject(tray);var slots=so.FindProperty("slots");
        for(int i=0;i<slots.arraySize;i++)
        {
            var slot=(RectTransform)slots.GetArrayElementAtIndex(i).objectReferenceValue;Rect(slot,tray.transform,(i-1)*320,0,300,280);
            Box("SlotMark"+i,tray.transform,(i-1)*320,-120,48,5,C("355366"));
        }
        Label("DragHint",ingame,"TAP TO ROTATE     /     DRAG TO PLACE",0,-462,970,26,22,Muted).characterSpacing=1;
        var status=Label("TurnStatus",ingame,"Make room for your next move.",0,-795,1000,24,22,Muted);
        var polish=ingame.gameObject.AddComponent<PolishHUD>();polish.status=status;polish.score=scoreText;
        var combo=Label("ComboStatus",ingame,"",0,600,900,32,24,Mint);polish.combo=combo;
        Button(shuffleButton,ingame,"SHUFFLE",-260,-862,470,100);
        Rect(shuffleCount.transform,shuffleButton.transform,178,0,65,70);Style(shuffleCount,32,Mint);
        Rect(bomb.transform,ingame,260,-862,470,100);bomb.gameObject.SetActive(true);
        foreach(var img in bomb.GetComponentsInChildren<Image>(true)){img.color=Color.clear;img.raycastTarget=false;}
        var bombImage=bomb.GetComponent<Image>();if(bombImage==null)bombImage=bomb.gameObject.AddComponent<Image>();bombImage.sprite=panel;bombImage.type=Image.Type.Sliced;bombImage.color=Card;bombImage.raycastTarget=true;
        Label("BombLabel",bomb.transform,"DRAG BOMB",-35,0,340,80,27,Text);
        Rect(bombCount.transform,bomb.transform,178,0,65,70);Style(bombCount,32,C("F1BD79"));
        Label("Footer",ingame,"No timer. Just one good move.",0,-940,960,35,22,Muted);
        // Settings stay above the game, but underneath modal screens.
        Button(soundButton,frame,"SOUND ON",-333,916,300,88);
        var soundLabel=soundButton.GetComponentInChildren<TMP_Text>();
        foreach(var t in soundButton.GetComponentsInChildren<TMP_Text>()) if(t.name=="PolishLabel")soundLabel=t;
        var restart=NewButton("NewGame",frame,"NEW GAME",333,916,300,88);
        // Confirmation prevents accidental loss of the current run.
        var confirm=Box("RestartConfirmation",frame,0,0,1080,1920,new Color(.03f,.07f,.11f,.96f));confirm.raycastTarget=true;
        Box("ConfirmCard",confirm.transform,0,0,900,550,Card);
        Label("ConfirmTitle",confirm.transform,"Start fresh?",0,140,850,85,56,Text);
        Label("ConfirmBody",confirm.transform,"Your current board will be cleared.",0,45,850,65,30,Muted);
        var keep=NewButton("KeepPlaying",confirm.transform,"KEEP PLAYING",-210,-120,380,105,true);
        var fresh=NewButton("StartFresh",confirm.transform,"NEW GAME",210,-120,380,105);
        var modal=confirm.gameObject.AddComponent<RestartConfirmation>();modal.panel=confirm.gameObject;modal.gameOverPanel=over;
        UnityEventTools.AddPersistentListener(restart.onClick,modal.Show);UnityEventTools.AddPersistentListener(keep.onClick,modal.Hide);UnityEventTools.AddPersistentListener(fresh.onClick,modal.Confirm);
        confirm.gameObject.SetActive(false);
        // A deliberately simple landing screen with real game pieces as the hero.
        Rect(start.transform,frame,0,0,1080,1920);start.transform.SetAsLastSibling();var startImage=start.GetComponent<Image>();startImage.sprite=background;startImage.type=Image.Type.Simple;startImage.color=Color.white;startImage.raycastTarget=true;
        Label("MenuEyebrow",start.transform,"A LITTLE SPACE FOR YOUR MIND",0,780,980,60,24,Muted).characterSpacing=3;
        Label("MenuTitle",start.transform,"TETRIS\n<color=#70E0C3>BLAST</color>",0,520,950,340,146,Text).fontStyle=FontStyles.Bold;
        Label("MenuTagline",start.transform,"Small moves. Big possibilities.",0,270,950,65,34,Muted);
        int[,] hero={{1,1,0,0,0,0},{1,1,0,0,1,0},{0,0,0,1,1,1},{0,1,0,0,0,0},{0,1,0,1,1,0},{0,1,1,0,0,0}};
        var heroRoot=Box("HeroBoard",start.transform,0,-80,660,660,Card);
        Color[] accents={Mint,C("F28B82"),C("F1BD79"),C("9FADFA")};
        for(int y=0;y<6;y++)for(int x=0;x<6;x++)
            Box("HeroCell",heroRoot.transform,(x-2.5f)*98,(2.5f-y)*98,88,88,hero[y,x]==1?accents[(y/2+x/3)%4]:C("22394A"),hero[y,x]==1?block:empty);
        Button(play,start.transform,"LET'S PLAY",0,-570,840,132,true);
        Label("MenuGuide",start.transform,"Place blocks. Clear lines. Find your flow.",0,-695,950,55,28,Muted);
        Label("MenuBottom",start.transform,"ROTATE WITH A TAP  /  PLAY AT YOUR PACE",0,-850,1000,45,21,Muted).characterSpacing=2;
        // Results: preserve the actual run summary supplied by GameOverPanel.
        Rect(over.transform,frame,0,0,1080,1920);over.transform.SetAsLastSibling();var overImage=over.GetComponent<Image>();overImage.sprite=null;overImage.color=new Color(.035f,.065f,.10f,.95f);overImage.raycastTarget=true;
        Box("ResultCard",over.transform,0,0,940,990,Card).transform.SetAsFirstSibling();
        var title=Label("ResultHeading",over.transform,"NICE RUN",0,300,850,100,74,Text);title.characterSpacing=5;
        Label("ResultSubtitle",over.transform,"A fresh board. A new possibility.",0,195,850,60,30,Muted);
        var summary=Label("RunSummary",over.transform,"",0,0,850,220,44,Mint);summary.enableWordWrapping=true;
        Set(over,"summaryText",summary);
        Button(retry,over.transform,"PLAY AGAIN",0,-290,760,125,true);
        Label("ResultFooter",over.transform,"Every move makes you better.",0,-400,850,45,26,Muted);
        // Feedback anchors sit above the board and never obscure the tray.
        Rect(Ref<RectTransform>(feedback,"textRoot"),ingame,0,140,850,160);
        Rect(Ref<RectTransform>(feedback,"comboRoot"),ingame,0,570,850,80);
        var floating=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/FloatingPoint.prefab");
        var floatRoot=PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(floating));
        foreach(var t in floatRoot.GetComponentsInChildren<TMP_Text>()) {Style(t,48,Text);t.enableAutoSizing=true;t.fontSizeMax=54;t.fontSizeMin=24;((RectTransform)t.transform).sizeDelta=new Vector2(850,110);}
        PrefabUtility.SaveAsPrefabAsset(floatRoot,"Assets/Prefabs/FloatingPoint.prefab");PrefabUtility.UnloadPrefabContents(floatRoot);
        var particles = new GameObject("ClearParticles",typeof(RectTransform));Rect(particles.transform,ingame,0,0,1080,1920);
        var burst=particles.AddComponent<ClearBurst>();Set(burst,"sprite",panel);
        UpdatePrefabs();ConfigureAudio(sound);
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToLandscapeLeft=false;PlayerSettings.allowedAutorotateToLandscapeRight=false;PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        layout.Refresh();EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();
        Debug.Log("Polish scene and assets saved.");
    }
    static void ConfigureAudio(SoundManager sound)
    {
        string[] names={"shuffle","clear","place","finish","rotate","bomb"};var so=new SerializedObject(sound);var clips=so.FindProperty("clips");clips.arraySize=names.Length;
        for(int i=0;i<names.Length;i++)clips.GetArrayElementAtIndex(i).objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/Polished/"+names[i]+".wav");so.ApplyModifiedPropertiesWithoutUndo();
        var source=Ref<AudioSource>(sound,"audioSource");source.volume=.8f;source.playOnAwake=false;source.spatialBlend=0;
        var combo=Ref<AudioSource>(sound,"comboAudio");combo.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/Polished/combo.wav");combo.playOnAwake=false;combo.spatialBlend=0;
        Set(sound,"tapClip",AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/Polished/tap.wav"));
    }
    static void UpdatePrefabs()
    {
        foreach(string path in new[]{"Assets/Prefabs/TileUI.prefab","Assets/Prefabs/Block.prefab","Assets/Prefabs/PieceL.prefab","Assets/Prefabs/PieceSquare.prefab","Assets/Prefabs/PieceStraight.prefab","Assets/Prefabs/PieceTriangle.prefab"})
        {
            var go=PrefabUtility.LoadPrefabContents(path);
            foreach(var tile in go.GetComponentsInChildren<Tile>(true))
            {
                var image=Ref<Image>(tile,"image");image.sprite=block;image.type=Image.Type.Sliced;image.color=C("22394A");
                var so=new SerializedObject(tile);so.FindProperty("color").colorValue=C("22394A");so.ApplyModifiedPropertiesWithoutUndo();
            }
            foreach(var b in go.GetComponentsInChildren<Block>(true)){var image=Ref<Image>(b,"image");image.sprite=block;image.type=Image.Type.Sliced;}
            PrefabUtility.SaveAsPrefabAsset(go,path);PrefabUtility.UnloadPrefabContents(go);
        }
    }
    static void GenerateArt()
    {
        panel=Make("panel",128,(x,y)=>Rounded(x,y,128,24,false),new Vector4(32,32,32,32));
        block=Make("block",128,(x,y)=>Rounded(x,y,128,18,true),new Vector4(24,24,24,24));
        empty=Make("cell",128,(x,y)=>Rounded(x,y,128,18,false),new Vector4(24,24,24,24));
        background=Make("atmosphere",512,(x,y)=>
        {
            float u=x/511f,v=y/511f;
            Color c=Color.Lerp(C("0C1725"),C("152B3A"),v);
            float glow=Mathf.Exp(-((u-.8f)*(u-.8f)*8+(v-.8f)*(v-.8f)*7));
            return Color.Lerp(c,C("204D52"),glow*.38f);
        },Vector4.zero);
    }
    static Color Rounded(int x,int y,int size,float radius,bool bevel)
    {
        float cx=Mathf.Max(Mathf.Abs(x-(size-1)*.5f)-(size*.5f-radius-2),0);
        float cy=Mathf.Max(Mathf.Abs(y-(size-1)*.5f)-(size*.5f-radius-2),0);
        float alpha=Mathf.Clamp01(radius-Mathf.Sqrt(cx*cx+cy*cy));
        float light=bevel?Mathf.Lerp(.72f,1,y/(float)size):1;
        if(bevel && y>size-9)light=1;
        return new Color(light,light,light,alpha);
    }
    static Sprite Make(string name,int size,Func<int,int,Color> pixel,Vector4 border)
    {
        string path=Art+"/"+name+".png";var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);
        var pixels=new Color[size*size];for(int y=0;y<size;y++)for(int x=0;x<size;x++)pixels[y*size+x]=pixel(x,y);
        tex.SetPixels(pixels);tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spriteBorder=border;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
