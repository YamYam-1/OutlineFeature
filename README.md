# OutlineFeature

Render Graph 기반의 Custom Render Pass를 이용하여 Object Outline을 구현한 프로젝트입니다.
Outline이 필요한 오브젝트만 다시 렌더링하고, Vertex Shader에서 Normal 방향으로 Mesh를 확장하여 외곽선을 표현합니다.

---

## Demo

<img width="844" height="925" alt="Image" src="https://github.com/user-attachments/assets/b1d69e51-4e95-44c8-9859-ef709ad9f184" />

Outline Pass 가 생긴 것을 확인 가능

---

## Tech Stack

- Universal Render Pipeline (URP)
- HLSL
- Render Feature

---

## Features

ScriptableRendererFeature를 이용하여 URP Pipeline에 Custom Render Pass를 등록합니다.
```cpp
public override void AddRenderPasses(
    ScriptableRenderer renderer,
    ref RenderingData renderingData)
{
    renderer.EnqueuePass(m_Pass);
}
```
Render Graph를 이용하여 Outline Pass를 생성합니다.
Render Graph는 Pass 간의 리소스 의존성을 관리하고, 불필요한 리소스 생성 및 복사를 최소화합니다.
```cpp
using var builder =
    renderGraph.AddRasterRenderPass<PassData>(
        "Object Outline Pass",
        out var passData);
```
Pass에서 사용할 Color Buffer와 Depth Buffer를 등록합니다.

```cpp
builder.SetRenderAttachment(
    resourceData.cameraColor,
    0,
    AccessFlags.ReadWrite);

builder.SetRenderAttachmentDepth(
    resourceData.cameraDepth,
    AccessFlags.ReadWrite);
```

씬을 전환하는 과정에서 생성한 Outline Material이 해제되지 않아 메모리가 유지되는 문제를 확인했습니다.
Render Pass에서 생성한 Material은 Unity가 자동으로 관리하지 않기 때문에 Dispose()를 호출하여 명시적으로 리소스를 해제하도록 수정했습니다.
```cpp
public void CleanUp()
{
    CoreUtils.Destroy(outlineMaterial);
}

protected override void Dispose(bool disposing)
{
    if (disposing)
    {
        m_Pass.CleanUp();
    }
}
```
추후에 postprocessing 위한 Full Screen Pass를 추가할 예정입니다.
```cpp

using var builder = renderGraph.AddRasterRenderPass<PassData>("Custom Lens Flare Pass", out var passData);

passData.material = LensFlareMaterial;
passData.color = settings.FlareColor;
passData.source = resourceData.activeColorTexture;
passData.noise = settings.NoiseTexture;

TextureDesc desc = renderGraph.GetTextureDesc(passData.source);
desc.name = "Color Lens Flare";
desc.clearBuffer = false;
TextureHandle destination = renderGraph.CreateTexture(desc);

builder.UseTexture(passData.source, AccessFlags.Read);
builder.SetRenderAttachment(destination, 0, AccessFlags.Write);

resourceData.cameraColor = destination;

builder.SetRenderFunc((PassData data, RasterGraphContext context) =>
{
data.material.SetTexture(NoiseTexId, data.noise);
data.material.SetColor(FlareColorId, data.color);
Blitter.BlitTexture(context.cmd, data.source, new Vector4(1, 1, 0, 0), data.material, 0);
}
```

### 
---

## Refrence
- Understanding URP: Implementing Renderer Features with Render Graph
