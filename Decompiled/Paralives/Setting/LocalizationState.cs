using System;

namespace Setting;

[Flags]
public enum LocalizationState
{
	None = 0,
	New = 1,
	ManuallyChanged = 2,
	ChangedOnProofreadingImport = 4,
	Localized = 8,
	ToRework = 0x10,
	ToRetranslate = 0x20,
	MissingTranslation = 0x40,
	SentToLocalization = 0x80
}
