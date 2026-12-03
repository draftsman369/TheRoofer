using System.Collections.Generic;
using UnityEngine;
namespace TheRoofer
{
    // A small visibility graph for the tutorial courtyard's static furniture.
    internal sealed class CourtyardEscortRoute
    {
        readonly List<Bounds> obstacles=new List<Bounds>();
        readonly List<Vector3> path=new List<Vector3>();
        Vector3 destination; int next; bool ready;
        public Vector3 Next(Transform actor,Vector3 goal)
        {
            if(!ready || (goal-destination).sqrMagnitude>.01f)Build(actor,goal);
            while(next<path.Count && Vector3.Distance(actor.position,path[next])<.015f)next++;
            return next<path.Count?path[next]:actor.position;
        }
        public void Reset(){ready=false;}
        bool Clear(Vector3 a,Vector3 b)
        {
            Vector3 delta=b-a;float length=delta.magnitude;
            if(length<.001f)return true;
            var ray=new Ray(a,delta/length);
            foreach(var bounds in obstacles)
                if(bounds.Contains(a)||bounds.Contains(b)||(bounds.IntersectRay(ray,out float hit)&&hit<length))return false;
            return true;
        }
        void Build(Transform actor,Vector3 goal)
        {
            ready=true;destination=goal;next=0;path.Clear();obstacles.Clear();
            var start=actor.position;goal.y=start.y;
            foreach(var c in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))
            {
                if(!c.enabled||c.isTrigger||c.transform.IsChildOf(actor)||c.GetComponentInParent<FirstPersonController>()!=null)continue;
                var b=c.bounds;
                if(b.max.y<=start.y+.12f||b.min.y>=start.y+1.8f)continue;
                if(Vector3.Distance(new Vector3(b.center.x,start.y,b.center.z),start)>14f)continue;
                // Allow room for the instructor's shoulders, not just his centre.
                b=new Bounds(new Vector3(b.center.x,start.y,b.center.z),new Vector3(b.size.x+1.2f,2,b.size.z+1.2f));
                obstacles.Add(b);
            }
            var nodes=new List<Vector3>{start,goal};
            foreach(var b in obstacles){
                float x0=b.min.x-.03f,x1=b.max.x+.03f,z0=b.min.z-.03f,z1=b.max.z+.03f;
                nodes.Add(new Vector3(x0,start.y,z0));nodes.Add(new Vector3(x0,start.y,z1));
                nodes.Add(new Vector3(x1,start.y,z0));nodes.Add(new Vector3(x1,start.y,z1));
            }
            var cost=new float[nodes.Count];var previous=new int[nodes.Count];var visited=new bool[nodes.Count];
            for(int i=0;i<nodes.Count;i++){cost[i]=float.PositiveInfinity;previous[i]=-1;}cost[0]=0;
            for(int iteration=0;iteration<nodes.Count;iteration++){
                int u=-1;for(int i=0;i<nodes.Count;i++)if(!visited[i]&&(u<0||cost[i]<cost[u]))u=i;
                if(u<0||float.IsPositiveInfinity(cost[u]))break;if(u==1)break;visited[u]=true;
                for(int v=0;v<nodes.Count;v++){
                    if(visited[v]||v==u||!Clear(nodes[u],nodes[v]))continue;
                    float candidate=cost[u]+Vector3.Distance(nodes[u],nodes[v]);
                    if(candidate<cost[v]){cost[v]=candidate;previous[v]=u;}
                }
            }
            if(previous[1]<0)return; // Stop safely if no route exists.
            for(int i=1;i!=0;i=previous[i])path.Add(nodes[i]);
            path.Reverse();
        }
    }
}
