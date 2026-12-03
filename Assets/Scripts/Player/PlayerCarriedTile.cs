using UnityEngine;
namespace TheRoofer
{
    public sealed class PlayerCarriedTile : MonoBehaviour
    {
        private TileDefinition current;
        private GameObject visual;
        private Camera view;
        private PlayerTilePlacement placement;
        public bool IsVisible => visual != null && visual.activeInHierarchy;
        private void Awake() { view=GetComponentInChildren<Camera>(); placement=GetComponent<PlayerTilePlacement>(); }
        private void LateUpdate()
        {
            var mission=ObjectiveManager.Instance;
            var tile=mission!=null?mission.CarriedTile:null;
            if(tile!=current) { Clear(); current=tile; if(tile!=null) Build(tile); }
            if(visual!=null) visual.SetActive(placement==null || !placement.IsPlacing);
        }
        private void Build(TileDefinition tile)
        {
            if(view==null)return;
            GameObject source=tile.visualPrefab;
            foreach(var supply in Object.FindObjectsByType<MaterialSupply>(FindObjectsSortMode.None))
                if(supply.Tile==tile && supply.SampleVisual!=null) { source=supply.SampleVisual; break; }
            if(source==null)return;
            visual=new GameObject("Tuile transportée");
            var content=new GameObject("Modèle").transform;
            content.SetParent(visual.transform,false);
            bool hasBounds=false; Bounds bounds=new Bounds();
            foreach(var filter in source.GetComponentsInChildren<MeshFilter>(true))
            {
                var renderer=filter.GetComponent<MeshRenderer>();
                if(filter.sharedMesh==null || renderer==null)continue;
                var part=new GameObject(filter.name,typeof(MeshFilter),typeof(MeshRenderer));
                part.transform.SetParent(content,false);
                part.transform.localPosition=Quaternion.Inverse(source.transform.rotation)*(filter.transform.position-source.transform.position);
                part.transform.localRotation=Quaternion.Inverse(source.transform.rotation)*filter.transform.rotation;
                part.transform.localScale=filter.transform.lossyScale;
                part.GetComponent<MeshFilter>().sharedMesh=filter.sharedMesh;
                var meshRenderer=part.GetComponent<MeshRenderer>();
                meshRenderer.sharedMaterials=renderer.sharedMaterials;
                meshRenderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                if(!hasBounds){bounds=meshRenderer.bounds;hasBounds=true;}else bounds.Encapsulate(meshRenderer.bounds);
            }
            if(hasBounds) {
                float scale=.48f/Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z,.001f);
                content.localScale=Vector3.one*scale;
                content.localPosition=-bounds.center*scale;
            }
            visual.transform.SetParent(view.transform,false);
            visual.transform.localPosition=new Vector3(.18f,-.24f,.72f);
            visual.transform.localRotation=Quaternion.Euler(-18,-12,0);
        }
        private void Clear(){if(visual!=null)Destroy(visual);visual=null;}
        private void OnDisable(){if(visual!=null)visual.SetActive(false);}
        private void OnDestroy(){Clear();}
    }
}
