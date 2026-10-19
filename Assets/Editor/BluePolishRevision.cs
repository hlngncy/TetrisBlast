using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using Object=UnityEngine.Object;

public static class BluePolishRevision
{
    static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
    static T Find<T>()where T:Object=>Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
    static T Ref<T>(Object o,string p)where T:Object=>(T)new SerializedObject(o).FindProperty(p).objectReferenceValue;
    static void Set(Object o,string p,Object value){var so=new SerializedObject(o);so.FindProperty(p).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
    static Transform Named(Transform root,string name)=>root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name==name);
    static void R(Transform t,Transform parent,float x,float y,float w,float h)
    {
        t.SetParent(parent,false);var r=(RectTransform)t;r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);r.localScale=Vector3.one;
    }
    static GameIcon Icon(Transform parent,string name,GameIcon.Symbol symbol,float x,float y,float size,Color? tint=null)
    {
        var existing=Named(parent,name);if(existing!=null)Object.DestroyImmediate(existing.gameObject);
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(GameIcon));R(go.transform,parent,x,y,size,size);
        var icon=go.GetComponent<GameIcon>();icon.Kind=symbol;icon.color=tint??C("D7E8FF");icon.raycastTarget=false;return icon;
    }
    static void HideLabels(Transform parent)
    {
        foreach(var t in parent.GetComponentsInChildren<TMP_Text>(true))t.enabled=false;
    }
    public static void Apply()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        var canvas=GameObject.FindGameObjectWithTag("Canvas").GetComponent<Canvas>();
        var frame=Named(canvas.transform,"PolishedFrame");
        var font=Font();
        foreach(var t in canvas.GetComponentsInChildren<TMP_Text>(true))
        {
            t.font=font;t.fontSharedMaterial=font.material;
            t.text=t.text.Replace("70E0C3","65A5FF");
            t.color=Remap(t.color);
            if(t.name=="MenuTitle")t.characterSpacing=0;
        }
        foreach(var image in canvas.GetComponentsInChildren<Image>(true))image.color=Remap(image.color);
        var board=Find<BoardView>();
        board.GetComponent<Image>().color=C("102649");
        var ingame=board.transform.parent;
        Named(ingame,"BoardRim").GetComponent<Image>().color=C("294B7D");
        var hud=Find<PolishHUD>();hud.combo.color=C("79AEFF");
        var scoreUI=Find<ScoreUI>();Ref<TMP_Text>(scoreUI,"highScoreText").color=C("79AEFF");
        // Replace words with icons, keeping generous, consistent hit targets.
        var sound=Find<SoundManager>();
        var soundButton=Ref<Image>(sound,"soundButtonImage").GetComponentInParent<Button>();
        HideLabels(soundButton.transform);R(soundButton.transform,frame,408,900,120,104);
        soundButton.GetComponent<Image>().enabled=true;
        soundButton.GetComponent<Image>().color=C("183663");
        var speaker=Icon(soundButton.transform,"SoundIcon",GameIcon.Symbol.SoundOn,0,0,70);
        Set(sound,"soundIcon",speaker);
        var music=Named(frame,"MusicToggle");if(music!=null)Object.DestroyImmediate(music.gameObject);
        foreach(var source in sound.GetComponents<AudioSource>())
            if(source!=Ref<AudioSource>(sound,"audioSource") && source!=Ref<AudioSource>(sound,"comboAudio"))Object.DestroyImmediate(source);
        var restart=Named(frame,"NewGame");HideLabels(restart);R(restart,frame,-408,900,120,104);
        restart.GetComponent<Image>().color=C("183663");Icon(restart,"RestartIcon",GameIcon.Symbol.Restart,0,0,68);
        var wordmark=Named(ingame,"Wordmark");R(wordmark,ingame,0,900,640,80);wordmark.GetComponent<TMP_Text>().fontSize=44;
        var shuffle=Find<ShuffleManager>();var shuffleButton=Ref<Button>(shuffle,"shuffleButton");
        HideLabels(shuffleButton.transform);R(shuffleButton.transform,ingame,-250,-862,450,110);
        shuffleButton.GetComponent<Image>().color=C("1C3D70");Icon(shuffleButton.transform,"ShuffleIcon",GameIcon.Symbol.Shuffle,0,0,76);
        Badge(Ref<TMP_Text>(shuffle,"remainingShuffleText"),shuffleButton.transform,font);
        var bomb=Find<BombManager>();HideLabels(bomb.transform);R(bomb.transform,ingame,250,-862,450,110);
        bomb.GetComponent<Image>().color=C("1C3D70");var bombIcon=Icon(bomb.transform,"BombIcon",GameIcon.Symbol.Bomb,0,0,84);
        Set(bomb,"dragIcon",bombIcon.rectTransform);Badge(Ref<TMP_Text>(bomb,"bombCountText"),bomb.transform,font);
        // Secondary icon cues make the score and tutorial easier to scan.
        Icon(ingame,"BestTrophy",GameIcon.Symbol.Trophy,400,750,42,C("92BDFF"));
        Icon(ingame,"ScoreSpark",GameIcon.Symbol.Spark,-400,750,40,C("92BDFF"));
        Icon(ingame,"RotateHintIcon",GameIcon.Symbol.Rotate,-380,-462,40,C("92A9CC"));
        var start=Find<StartPanel>();var play=start.GetComponentInChildren<Button>(true);
        Icon(play.transform,"PlayIcon",GameIcon.Symbol.Play,285,0,56,Color.white);
        foreach(var t in play.GetComponentsInChildren<TMP_Text>(true))if(t.enabled)t.color=Color.white;
        var over=Find<GameOverPanel>();var again=over.GetComponentInChildren<Button>(true);
        Icon(again.transform,"AgainIcon",GameIcon.Symbol.Restart,260,0,52,Color.white);
        foreach(var t in again.GetComponentsInChildren<TMP_Text>(true))if(t.enabled)t.color=Color.white;
        Ref<TMP_Text>(over,"summaryText").color=C("80B3FF");
        var confirm=Find<RestartConfirmation>();foreach(var t in confirm.GetComponentsInChildren<TMP_Text>(true))if(t.name=="PolishLabel")t.color=Color.white;
        // Update actual block prefabs and every spawned feedback label too.
        foreach(string path in new[]{"Assets/Prefabs/TileUI.prefab","Assets/Prefabs/FloatingPoint.prefab"})
        {
            var go=PrefabUtility.LoadPrefabContents(path);
            foreach(var t in go.GetComponentsInChildren<TMP_Text>(true)){t.font=font;t.fontSharedMaterial=font.material;}
            var tile=go.GetComponent<Tile>();if(tile!=null){var so=new SerializedObject(tile);so.FindProperty("color").colorValue=C("213D62");so.ApplyModifiedPropertiesWithoutUndo();Ref<Image>(tile,"image").color=C("213D62");}
            PrefabUtility.SaveAsPrefabAsset(go,path);PrefabUtility.UnloadPrefabContents(go);
        }
        Background();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();
        Debug.Log("Blue theme, Outfit and icon controls saved.");
    }
    static Color Remap(Color c)
    {
        float alpha=c.a;if(alpha==0)return c;
        Color result=c;
        if(c.r>.8f && c.g>.8f && c.b>.8f)result=C("EEF4FF");
        else if(c.g>c.r*1.45f && c.g>c.b*1.04f && c.g>.5f)result=C("4089F5");
        else if(c.g>c.r && c.b>c.g && c.b<.4f)result=c.b>.19f?C("192F51"):C("0A1933");
        else if(c.r>.4f && c.r<.7f && c.b>c.r && c.g<c.b)result=C("93AACC");
        result.a=alpha;return result;
    }
    static void Badge(TMP_Text t,Transform parent,TMP_FontAsset font)
    {
        var panel=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Visuals/Polished/panel.png");
        var old=Named(parent,"CountBadge");if(old!=null){t.transform.SetParent(parent,false);Object.DestroyImmediate(old.gameObject);}
        var go=new GameObject("CountBadge",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));R(go.transform,parent,166,0,58,58);
        var image=go.GetComponent<Image>();image.sprite=panel;image.type=Image.Type.Sliced;image.color=C("305B95");image.raycastTarget=false;
        R(t.transform,go.transform,0,0,58,58);t.font=font;t.fontSharedMaterial=font.material;t.enabled=true;t.color=Color.white;t.fontSize=29;
    }
    static TMP_FontAsset Font()
    {
        const string path="Assets/Fonts/Outfit/Outfit-Medium SDF.asset";
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);if(font!=null)return font;
        var source=AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Outfit/Outfit-Medium.ttf");
        // TMP 3.0.6 creates a zero-sized texture in CreateFontAsset, rejected by Unity 2023.
        // Clone the existing SDF configuration and initialize a real atlas before clearing glyphs.
        var template=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        font=Object.Instantiate(template);
        font.material=new Material(template.material);
        var config=new SerializedObject(font);
        config.FindProperty("m_AtlasWidth").intValue=2048;
        config.FindProperty("m_AtlasHeight").intValue=2048;
        config.FindProperty("m_AtlasPadding").intValue=8;
        config.FindProperty("m_AtlasRenderMode").intValue=(int)GlyphRenderMode.SDFAA;
        config.FindProperty("m_SourceFontFile").objectReferenceValue=source;
        config.FindProperty("m_SourceFontFileGUID").stringValue=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source));
        config.FindProperty("m_SourceFontFile_EditorRef").objectReferenceValue=source;
        config.ApplyModifiedPropertiesWithoutUndo();
        font.atlasTextures=new[]{new Texture2D(2048,2048,TextureFormat.Alpha8,false)};
        font.material.mainTexture=font.atlasTextures[0];
        font.material.SetFloat("_TextureWidth",2048);font.material.SetFloat("_TextureHeight",2048);
        font.material.SetFloat("_GradientScale",9);
        font.atlasPopulationMode=AtlasPopulationMode.Dynamic;
        font.ClearFontAssetData();
        FontEngine.InitializeFontEngine();FontEngine.LoadFontFace(source,64);
        font.faceInfo=FontEngine.GetFaceInfo();
        font.name="Outfit-Medium SDF";
        string characters=new string(Enumerable.Range(32,95).Select(x=>(char)x).ToArray())+"çğıöşüÇĞİÖŞÜ×•’–";
        if(!font.TryAddCharacters(characters,out string missing))throw new Exception("Missing Outfit glyphs: "+missing);
        AssetDatabase.CreateAsset(font,path);
        AssetDatabase.AddObjectToAsset(font.material,font);
        foreach(var texture in font.atlasTextures){texture.name="Outfit Atlas";AssetDatabase.AddObjectToAsset(texture,font);}
        font.atlasPopulationMode=AtlasPopulationMode.Static;EditorUtility.SetDirty(font);return font;
    }
    static void Background()
    {
        var tex=new Texture2D(512,512,TextureFormat.RGBA32,false);
        var pixels=new Color[512*512];
        for(int y=0;y<512;y++)for(int x=0;x<512;x++)
        {
            float u=x/511f,v=y/511f;var c=Color.Lerp(C("07142C"),C("142E56"),v);
            float glow=Mathf.Exp(-((u-.8f)*(u-.8f)*7+(v-.8f)*(v-.8f)*7));pixels[y*512+x]=Color.Lerp(c,C("245493"),glow*.25f);
        }
        tex.SetPixels(pixels);tex.Apply();File.WriteAllBytes("Assets/Visuals/Polished/atmosphere.png",tex.EncodeToPNG());Object.DestroyImmediate(tex);AssetDatabase.ImportAsset("Assets/Visuals/Polished/atmosphere.png");
    }
}
