public class UIStoryboardElementEditPerspective
{
	public bool IsOrthographic;

	[VisibilityBasedOnBoolField("IsOrthographic", true)]
	public float OrthographicSizeAtStart = 5f;

	[VisibilityBasedOnBoolField("IsOrthographic", true)]
	public float OrthographicSizeAtEnd = 5f;

	[VisibilityBasedOnBoolField("IsOrthographic", true, VisibleIfTargetBoolFieldValueIsTrue = false)]
	public float FieldOfViewAtStart = 45f;

	[VisibilityBasedOnBoolField("IsOrthographic", true, VisibleIfTargetBoolFieldValueIsTrue = false)]
	public float FieldOfViewAtEnd = 45f;
}
