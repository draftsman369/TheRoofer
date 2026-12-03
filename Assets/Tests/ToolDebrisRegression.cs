using UnityEngine;using System;using System.IO;
namespace TheRoofer.Tests{
public sealed class ToolDebrisRegression:MonoBehaviour{
public static string Report;public static bool Finished;
void Start(){int passed=0;var visual=new GameObject("Test debris");try{
TileToolWork.RefreshDebris(null,new float[3]);passed++;
TileToolWork.RefreshDebris(new GameObject[0],new float[3]);passed++;
TileToolWork.RefreshDebris(new[]{visual},new float[]{.5f,0,0});if(Mathf.Abs(visual.transform.localScale.x-.1f)>.001f)throw new Exception("Partial debris visual incorrect");passed++;
TileToolWork.RefreshDebris(new[]{visual,null,null},new float[]{1});if(visual.activeSelf)throw new Exception("Completed debris still visible");passed++;
TileToolWork.RefreshDebris(new[]{visual},new float[0]);passed++;
TileToolWork.RefreshDebris(new GameObject[3],new float[3]);passed++;
TileToolWork.RefreshDebris(new[]{visual},null);passed++;
Report=passed+" debris regression checks passed; failures: 0";
}catch(Exception e){Report="FAIL "+e;}finally{Destroy(visual);Finished=true;File.WriteAllText("C:/Users/zcsou/Documents/Codex/2026-09-18/are/outputs/tool-debris-tests.txt",Report);Debug.Log(Report);Destroy(gameObject);}}
}}