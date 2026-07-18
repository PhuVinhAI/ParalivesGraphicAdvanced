public class MessageUpdateConnectItemOnSegment : MessageBase
{
	public SegmentObject SegmentToChange;

	public int OldThickness;

	public int NewThickness;

	public int ThicknessChange => NewThickness - OldThickness;
}
