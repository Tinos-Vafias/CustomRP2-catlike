using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

/// <summary>
/// Downgrade camera inspector to generic default to avoid warnings:
/// Your project uses a scriptable render pipeline. You can use Camera.GetCommandBuffers only with the built-in renderer.
/// </summary>
[CanEditMultipleObjects]
[CustomEditor(typeof(Camera))]
[SupportedOnRenderPipeline(typeof(CustomRenderPipelineAsset))]
public class CustomCameraEditor : Editor {}
