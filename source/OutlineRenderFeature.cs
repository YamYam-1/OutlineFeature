using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ObjectOutlineRendererFeature : ScriptableRendererFeature
{
    [System.Serializable]
    public class Settings
    {
        public LayerMask layerMask;
        public Color outlineColor= Color.white;
        public float outlineThickness = 0.05f;
        public RenderPassEvent passEvent = RenderPassEvent.AfterRenderingTransparents;
    }

    public Settings settings = new Settings();

    ObjectOutlineRenderPass m_Pass;

    // 렌더러 초기화 및 렌더 패스 인스턴스화
    public override void Create()
    {
        m_Pass = new ObjectOutlineRenderPass(settings);
    }


    // 매 프레임 마다 URP rendering pipeline을 갱신할 때마다 불려짐, custom stage에 renderer Feature 추가 (얘도 새로운 custom stage)
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(m_Pass);
    }

    protected override void Dispose(bool disposing)
    {
        if(disposing)
        {
            m_Pass.CleanUp();
        }
    }
}
