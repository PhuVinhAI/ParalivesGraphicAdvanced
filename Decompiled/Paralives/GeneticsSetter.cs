using System;
using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class GeneticsSetter : SetterBase
{
	public TestGenomeSetter TestedGenome
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("TestedGenome", typeof(TestGenome), -1, 0uL));
			return new TestGenomeSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionApplyVisualBasedOnGenome
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionApplyVisualBasedOnGenome", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionGetGenomeBasedOnVisual
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionGetGenomeBasedOnVisual", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionSetGenome
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionSetGenome", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public TestGenomeSetter TestGenomeParent0
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("TestGenomeParent0", typeof(TestGenome), -1, 0uL));
			return new TestGenomeSetter
			{
				Setter = this
			};
		}
	}

	public TestGenomeSetter TestGenomeParent1
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("TestGenomeParent1", typeof(TestGenome), -1, 0uL));
			return new TestGenomeSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionChangeTraitStats
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionChangeTraitStats", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionTestTraitStats
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionTestTraitStats", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ColorAlgorithmTestResultSetter ClosestColorLAB
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ClosestColorLAB", typeof(ColorAlgorithmTestResult), -1, 0uL));
			return new ColorAlgorithmTestResultSetter
			{
				Setter = this
			};
		}
	}

	public ColorAlgorithmTestResultSetter ClosestColorRGB
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ClosestColorRGB", typeof(ColorAlgorithmTestResult), -1, 0uL));
			return new ColorAlgorithmTestResultSetter
			{
				Setter = this
			};
		}
	}

	public ColorAlgorithmTestResultSetter ClosestColorHSV
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ClosestColorHSV", typeof(ColorAlgorithmTestResult), -1, 0uL));
			return new ColorAlgorithmTestResultSetter
			{
				Setter = this
			};
		}
	}

	public GeneticsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Genetics>();
		Type = typeof(Genetics);
	}

	public TraitSetter Traits_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Traits", typeof(Trait[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Traits", typeof(Trait), index, guid));
		return new TraitSetter
		{
			Setter = this
		};
	}

	public void Traits_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Traits", typeof(Trait[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Traits_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Traits", typeof(Trait[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public PhenotypeSetter AllPhenotypes_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllPhenotypes", typeof(Phenotype[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllPhenotypes", typeof(Phenotype), index, guid));
		return new PhenotypeSetter
		{
			Setter = this
		};
	}

	public void AllPhenotypes_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllPhenotypes", typeof(Phenotype[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllPhenotypes_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllPhenotypes", typeof(Phenotype[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public FloatTraitTypeSetter FloatTraitTypes_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FloatTraitTypes", typeof(FloatTraitType[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("FloatTraitTypes", typeof(FloatTraitType), index, guid));
		return new FloatTraitTypeSetter
		{
			Setter = this
		};
	}

	public void FloatTraitTypes_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FloatTraitTypes", typeof(FloatTraitType[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void FloatTraitTypes_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FloatTraitTypes", typeof(FloatTraitType[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public GeneSetter Genes_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Genes", typeof(Gene[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Genes", typeof(Gene), index, guid));
		return new GeneSetter
		{
			Setter = this
		};
	}

	public void Genes_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Genes", typeof(Gene[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Genes_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Genes", typeof(Gene[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public AlleleSetter AllAlleles_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllAlleles", typeof(Allele[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllAlleles", typeof(Allele), index, guid));
		return new AlleleSetter
		{
			Setter = this
		};
	}

	public void AllAlleles_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllAlleles", typeof(Allele[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllAlleles_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllAlleles", typeof(Allele[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public GeneticsTagSetter AllTags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllTags", typeof(GeneticsTag[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllTags", typeof(GeneticsTag), index, guid));
		return new GeneticsTagSetter
		{
			Setter = this
		};
	}

	public void AllTags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllTags", typeof(GeneticsTag[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllTags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllTags", typeof(GeneticsTag[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public FloatTraitRangesForAllSexesSetter AllFloatTraitRanges_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFloatTraitRanges", typeof(FloatTraitRangesForAllSexes[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFloatTraitRanges", typeof(FloatTraitRangesForAllSexes), index, guid));
		return new FloatTraitRangesForAllSexesSetter
		{
			Setter = this
		};
	}

	public void AllFloatTraitRanges_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFloatTraitRanges", typeof(FloatTraitRangesForAllSexes[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllFloatTraitRanges_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFloatTraitRanges", typeof(FloatTraitRangesForAllSexes[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public WeightedBodyPresetSetter BodyPresetFeminine_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyPresetFeminine", typeof(WeightedBodyPreset[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyPresetFeminine", typeof(WeightedBodyPreset), index, guid));
		return new WeightedBodyPresetSetter
		{
			Setter = this
		};
	}

	public void BodyPresetFeminine_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyPresetFeminine", typeof(WeightedBodyPreset[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void BodyPresetFeminine_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyPresetFeminine", typeof(WeightedBodyPreset[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public WeightedBodyPresetSetter BodyPresetMasculine_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyPresetMasculine", typeof(WeightedBodyPreset[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyPresetMasculine", typeof(WeightedBodyPreset), index, guid));
		return new WeightedBodyPresetSetter
		{
			Setter = this
		};
	}

	public void BodyPresetMasculine_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyPresetMasculine", typeof(WeightedBodyPreset[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void BodyPresetMasculine_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyPresetMasculine", typeof(WeightedBodyPreset[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetGenderAssignedToFeminine(ulong genderAssignedToFeminine)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenderAssignedToFeminine", typeof(ulong), -1, 0uL));
		SetFieldValue(genderAssignedToFeminine);
	}

	public void SetGenderAssignedToMasculine(ulong genderAssignedToMasculine)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenderAssignedToMasculine", typeof(ulong), -1, 0uL));
		SetFieldValue(genderAssignedToMasculine);
	}

	public void SetTagEquipmentFeminine(ulong tagEquipmentFeminine)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TagEquipmentFeminine", typeof(ulong), -1, 0uL));
		SetFieldValue(tagEquipmentFeminine);
	}

	public void SetTagEquipmentMasculine(ulong tagEquipmentMasculine)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TagEquipmentMasculine", typeof(ulong), -1, 0uL));
		SetFieldValue(tagEquipmentMasculine);
	}

	public UlongAndGuidSetter TagsOfEquipmentsToGetFromRandomizedPremade_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TagsOfEquipmentsToGetFromRandomizedPremade", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("TagsOfEquipmentsToGetFromRandomizedPremade", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void TagsOfEquipmentsToGetFromRandomizedPremade_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TagsOfEquipmentsToGetFromRandomizedPremade", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void TagsOfEquipmentsToGetFromRandomizedPremade_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TagsOfEquipmentsToGetFromRandomizedPremade", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultLifestageOfChildCreatedInPAM(ulong defaultLifestageOfChildCreatedInPAM)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultLifestageOfChildCreatedInPAM", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultLifestageOfChildCreatedInPAM);
	}

	public void SetTestFloatTrait(bool testFloatTrait)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TestFloatTrait", typeof(bool), -1, 0uL));
		SetFieldValue(testFloatTrait);
	}

	public void SetTraitToTestStats(ulong traitToTestStats)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TraitToTestStats", typeof(ulong), -1, 0uL));
		SetFieldValue(traitToTestStats);
	}

	public ActiveGeneInControlPanelSetter GenesToTestStats0_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenesToTestStats0", typeof(ActiveGeneInControlPanel[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenesToTestStats0", typeof(ActiveGeneInControlPanel), index, guid));
		return new ActiveGeneInControlPanelSetter
		{
			Setter = this
		};
	}

	public void GenesToTestStats0_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenesToTestStats0", typeof(ActiveGeneInControlPanel[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void GenesToTestStats0_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenesToTestStats0", typeof(ActiveGeneInControlPanel[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ActiveGeneInControlPanelSetter GenesToTestStats1_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenesToTestStats1", typeof(ActiveGeneInControlPanel[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenesToTestStats1", typeof(ActiveGeneInControlPanel), index, guid));
		return new ActiveGeneInControlPanelSetter
		{
			Setter = this
		};
	}

	public void GenesToTestStats1_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenesToTestStats1", typeof(ActiveGeneInControlPanel[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void GenesToTestStats1_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenesToTestStats1", typeof(ActiveGeneInControlPanel[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetFloatTraitTypeToTestStats(ulong floatTraitTypeToTestStats)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FloatTraitTypeToTestStats", typeof(ulong), -1, 0uL));
		SetFieldValue(floatTraitTypeToTestStats);
	}

	public void SetDeformationsToTestStats(float2 deformationsToTestStats)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DeformationsToTestStats", typeof(float2), -1, 0uL));
		SetFieldValue(deformationsToTestStats);
	}

	public void SetTraitToTestColor(ulong traitToTestColor)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TraitToTestColor", typeof(ulong), -1, 0uL));
		SetFieldValue(traitToTestColor);
	}

	public void SetColorToTest(Color colorToTest)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ColorToTest", typeof(Color), -1, 0uL));
		SetFieldValue(colorToTest);
	}

	public GeneticsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
