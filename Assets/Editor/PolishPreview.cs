using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class PolishPreview
{
    const string Key = "BlockBlast.Preview";
    static int frame, stage;
    static double nextCapture;
    static PolishPreview() { EditorApplication.playModeStateChanged += Changed; }
    public static void Run()
    {
        SessionState.SetBool(Key, true);
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        EditorApplication.EnterPlaymode();
    }
    static void Changed(PlayModeStateChange change)
    {
        if (change != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key,false)) return;
        frame = stage = 0;
        nextCapture=EditorApplication.timeSinceStartup+1.5;
        EditorApplication.update += Tick;
    }
    static void Tick()
    {
        if (++frame < 70 || EditorApplication.timeSinceStartup<nextCapture) return;
        try
        {
            if(stage == 0)
            {
                Capture("/tmp/blockblast-menu.png",540,960);
                Object.FindFirstObjectByType<StartPanel>().gameObject.SetActive(false);
                GameSession.StartNewGame();
                var board = Object.FindFirstObjectByType<BoardView>();
                for(int y=3;y<8;y++) for(int x=0;x<8;x++)
                    if ((x*3+y*7)%5>1 && !(x==4 && y<6)) board.GetTile(x,y).Occupy((PieceType)((x/2+y)%4));
                Object.FindFirstObjectByType<ComboManager>().RegisterTurn(3);
                stage++; frame=0; nextCapture=EditorApplication.timeSinceStartup+1.5; return;
            }
            if(stage == 1)
            {
                Capture("/tmp/blockblast-game.png",540,960);
                Capture("/tmp/blockblast-game-short.png",540,720);
                Capture("/tmp/blockblast-game-tall.png",540,1200);
                Capture("/tmp/blockblast-bomb-drag.png",540,960,true);
                Capture("/tmp/blockblast-bomb-vfx.png",540,960,false,1);
                Capture("/tmp/blockblast-line-vfx.png",540,960,false,2);
                GameSession.Finish(); stage++; frame=0; nextCapture=EditorApplication.timeSinceStartup+1.5; return;
            }
            Capture("/tmp/blockblast-result.png",540,960);
            SessionState.SetBool(Key,false);
            EditorApplication.update -= Tick;
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Capture(string path,int width,int height,bool bombDrag=false,int effect=0)
    {
        var canvas = GameObject.FindGameObjectWithTag("Canvas").GetComponent<Canvas>();
        var camera = Camera.main;
        var rt = new RenderTexture(width,height,24);
        camera.targetTexture=rt;
        camera.aspect=(float)width/height;
        canvas.renderMode=RenderMode.ScreenSpaceCamera;
        canvas.worldCamera=camera;
        canvas.planeDistance=10;
        var scaler=canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor=width/1080f;
        Canvas.ForceUpdateCanvases();
        camera.Render();
        Canvas.ForceUpdateCanvases();
        foreach(var c in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            if(c.GetType().Name=="PolishLayout") c.SendMessage("Refresh",SendMessageOptions.DontRequireReceiver);
        Canvas.ForceUpdateCanvases();
        BombManager bomb=null;
        PointerEventData pointer=null;
        if(bombDrag)
        {
            bomb=Object.FindFirstObjectByType<BombManager>();
            var board=Object.FindFirstObjectByType<BoardView>();
            pointer=new PointerEventData(EventSystem.current)
            {
                position=camera.WorldToScreenPoint(board.GetTile(3,4).transform.position),
                pointerPressRaycast=new RaycastResult{module=canvas.GetComponent<GraphicRaycaster>()}
            };
            bomb.OnBeginDrag(pointer);bomb.OnDrag(pointer);
            Canvas.ForceUpdateCanvases();
        }
        if(effect>0)
        {
            var board=Object.FindFirstObjectByType<BoardView>();
            var tiles=new System.Collections.Generic.List<Tile>();
            if(effect==1)
            {
                Object.FindFirstObjectByType<BoardCoordinator>().GetCrossTiles(board.GetTile(3,4),tiles);
                Object.FindFirstObjectByType<BoardCoordinator>().Explode(tiles,board.GetTile(3,4));
            }
            else
            {
                Object.FindFirstObjectByType<ClearBurst>().SendMessage("ResetParticles",new GameStartedEvent());
                for(int x=0;x<board.Width;x++)
                {
                    var tile=board.GetTile(x,4);tile.Occupy(PieceType.L);tiles.Add(tile);tile.Unoccupy();
                }
                ClearBurst.Lines(board,tiles,1,4);
            }
            Object.FindFirstObjectByType<ClearBurst>().SendMessage("Advance",.12f);
            Canvas.ForceUpdateCanvases();
        }
        camera.Render();
        var previous=RenderTexture.active;
        RenderTexture.active=rt;
        var tex=new Texture2D(width,height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,width,height),0,0); tex.Apply();
        File.WriteAllBytes(path,tex.EncodeToPNG());
        if(bomb!=null){pointer.position=new Vector2(-1000,-1000);bomb.OnEndDrag(pointer);}
        RenderTexture.active=previous;
        camera.targetTexture=null;
        Object.DestroyImmediate(tex); Object.DestroyImmediate(rt);
        Debug.Log("Preview: "+path);
    }
}
