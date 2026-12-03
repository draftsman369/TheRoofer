using UnityEngine;using System.Collections;
namespace TheRoofer.Tests{
// The tutorial now exercises the storm investigation and manual tools.
public sealed class TutorialCoachSmokeTest:MonoBehaviour{
 public static bool Finished;public static string Report;
 IEnumerator Start(){DontDestroyOnLoad(gameObject);Finished=false;StormTutorialSmokeTest.Finished=false;gameObject.AddComponent<StormTutorialSmokeTest>();while(!StormTutorialSmokeTest.Finished)yield return null;Report=StormTutorialSmokeTest.Report;Finished=true;}
}}
