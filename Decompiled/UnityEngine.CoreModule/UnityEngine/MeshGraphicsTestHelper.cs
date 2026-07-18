using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
internal struct MeshGraphicsTestHelper
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	[FreeFunction("MeshGraphicsTestHelper::InternalEnableComputeBufferBindings")]
	internal static extern void InternalEnableComputeBufferBindings([NotNull("ArgumentNullException")] Mesh mesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	[FreeFunction("MeshGraphicsTestHelper::InternalEnableComputeBufferBindingsSkinned")]
	internal static extern void InternalEnableComputeBufferBindingsSkinned([NotNull("ArgumentNullException")] SkinnedMeshRenderer mesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	[FreeFunction("MeshGraphicsTestHelper::InternalAssignComputeBuffer")]
	internal static extern bool InternalAssignComputeBuffer([NotNull("ArgumentNullException")] Mesh mesh, [NotNull("ArgumentNullException")] ComputeShader shader, int kernelIndex, int iboTargetID, int vboTargetID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	[FreeFunction("MeshGraphicsTestHelper::InternalAssignComputeBufferSkinned")]
	internal static extern bool InternalAssignComputeBufferSkinned([NotNull("ArgumentNullException")] SkinnedMeshRenderer mesh, [NotNull("ArgumentNullException")] ComputeShader shader, int kernelIndex, int vboTargetID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	[FreeFunction("MeshGraphicsTestHelper::InternalSetChannelInfo")]
	internal static extern bool InternalSetChannelInfo([NotNull("ArgumentNullException")] Mesh mesh, [NotNull("ArgumentNullException")] ComputeShader shader, int kernelIndex, int vertexStrideID, int positionOffsetID, int normalOffsetID, int uvOffsetID, int colorOffsetID);
}
