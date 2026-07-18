using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class ProceduralAnimator : MonoBehaviour
{
	public List<CurrentConstraintGroup> CurrentConstraintGroups = new List<CurrentConstraintGroup>();

	public List<ulong> PreviousFrameContraintGroup = new List<ulong>();

	private GameObject _rigRoot;

	private GameObject _proceduralRigObject;

	private GameObject _targetsParent;

	private Rig _rig;

	private RigBuilder _rigBuilder;

	private List<(ulong GUID, ulong identifier)> _constraintGroupsToAdd = new List<(ulong, ulong)>();

	private bool _wasInEdition;

	private GameObject _lookAtRigObject;

	private Rig _lookAtRig;

	private float _lookAtWeightLerpTimeElapsed;

	private float _targetWeightLookAt;

	private float _startValueToLerpFromLookAt;

	private bool _shouldLerpWeight;

	public CharacterVisual CharacterVisual { get; set; }

	public bool IsDirty { get; set; }

	private void Update()
	{
		if (!_wasInEdition && CharacterVisual.IsInEdition)
		{
			AnimationConstraintGroup[] allConstraintGroups = Settings.Get<AnimationProceduralConstraints>().AllConstraintGroups;
			foreach (AnimationConstraintGroup animationConstraintGroup in allConstraintGroups)
			{
				if (animationConstraintGroup.IsPAM)
				{
					AddConstraintGroup(animationConstraintGroup.GUID, 0uL);
				}
			}
		}
		if (_wasInEdition && !CharacterVisual.IsInEdition)
		{
			AnimationConstraintGroup[] allConstraintGroups = Settings.Get<AnimationProceduralConstraints>().AllConstraintGroups;
			for (int i = 0; i < allConstraintGroups.Length; i++)
			{
				if (allConstraintGroups[i].IsPAM)
				{
					RemoveAllConstraintGroups();
				}
			}
		}
		_wasInEdition = CharacterVisual.IsInEdition;
	}

	private void UpdateOptimizationTestTargets(CurrentConstraintGroup currentConstraintGroup)
	{
		foreach (CurrentConstraint currentConstraint in currentConstraintGroup.CurrentConstraints)
		{
			if (currentConstraint.Targets == null)
			{
				continue;
			}
			LocatorWithTransform[] targets = currentConstraint.Targets;
			foreach (LocatorWithTransform locatorWithTransform in targets)
			{
				if (locatorWithTransform.Locator != null && locatorWithTransform.Locator.Type == ConstraintLocatorType.WorldPosition)
				{
					locatorWithTransform.Target.position = locatorWithTransform.Locator.Position;
					locatorWithTransform.Target.rotation = Quaternion.Euler(locatorWithTransform.Locator.Rotation);
				}
			}
		}
	}

	public void UpdateRig()
	{
		foreach (CurrentConstraintGroup currentConstraintGroup in CurrentConstraintGroups)
		{
			UpdatePlantingConstraint(currentConstraintGroup);
		}
		if (IsDirty)
		{
			IsDirty = false;
			_rig.weight = 0f;
			ClearRig();
			BuildRig();
			_rig.weight = 1f;
		}
	}

	public void InitProceduralAnimator(CharacterVisual characterVisual, GameObject rigRoot)
	{
		CharacterVisual = characterVisual;
		_rigRoot = rigRoot;
		GameObject gameObject = new GameObject("ProceduralRig");
		gameObject.transform.parent = _rigRoot.transform;
		gameObject.transform.localPosition = Vector3.zero;
		_rig = gameObject.AddComponent<Rig>();
		_proceduralRigObject = gameObject;
		_rigBuilder = _rigRoot.GetComponent<RigBuilder>();
		if (_rigBuilder == null)
		{
			_rigBuilder = _rigRoot.AddComponent<RigBuilder>();
		}
		_rigBuilder.layers.Clear();
		_rigBuilder.layers.Add(new RigLayer(_rig));
		if (characterVisual.transform.Find("TargetsParent") == null)
		{
			_targetsParent = new GameObject("TargetsParent");
			_targetsParent.transform.parent = CharacterVisual.transform;
			_targetsParent.transform.localPosition = Vector3.zero;
		}
	}

	public void InitLookAtRig()
	{
		GameObject gameObject = new GameObject("LookAt");
		gameObject.transform.parent = _rigRoot.transform;
		gameObject.transform.localPosition = Vector3.zero;
		_lookAtRig = gameObject.AddComponent<Rig>();
		_lookAtRig.weight = 1f;
		_lookAtRigObject = gameObject;
		_rigBuilder.layers.Add(new RigLayer(_lookAtRig));
	}

	public void SetLookAtWeight(float rigTargetWeight)
	{
		if (_lookAtRig != null && _targetWeightLookAt != rigTargetWeight)
		{
			_startValueToLerpFromLookAt = _lookAtRig.weight;
			_shouldLerpWeight = true;
			_lookAtWeightLerpTimeElapsed = 0f;
		}
		_targetWeightLookAt = rigTargetWeight;
	}

	private void ClearRig()
	{
		if (_proceduralRigObject != null)
		{
			_rig.weight = 0f;
			CurrentConstraintGroups.Clear();
		}
		UnityEngine.Object.Destroy(_proceduralRigObject.gameObject);
		if (_targetsParent != null)
		{
			foreach (Transform item in _targetsParent.transform)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		if (_lookAtRigObject != null)
		{
			UnityEngine.Object.Destroy(_lookAtRigObject.gameObject);
		}
		_rigBuilder.layers.Clear();
		_rigBuilder.Clear();
		InitProceduralAnimator(CharacterVisual, _rigRoot);
	}

	public void RemoveAllConstraintGroups()
	{
		RemoveAllConstraintGroupsByIdentifier(0uL);
	}

	public void RemoveAllConstraintGroupsByIdentifier(ulong identifier)
	{
		for (int i = 0; i < CurrentConstraintGroups.Count; i++)
		{
			if (identifier == 0L || CurrentConstraintGroups[i].Identifier == identifier)
			{
				UnityEngine.Object.Destroy(CurrentConstraintGroups[i].RootObject);
				CurrentConstraintGroups[i].CurrentConstraints.Clear();
				CurrentConstraintGroups.RemoveAt(i);
				i--;
				IsDirty = true;
			}
		}
	}

	public void BuildRig()
	{
		AnimationProceduralConstraints animationProceduralConstraints = Settings.Get<AnimationProceduralConstraints>();
		foreach (var item in _constraintGroupsToAdd)
		{
			AnimationConstraintGroup constraintGroupByGUID = animationProceduralConstraints.GetConstraintGroupByGUID(item.GUID);
			GameObject gameObject = new GameObject();
			gameObject.name = constraintGroupByGUID.DisplayName;
			gameObject.transform.parent = _proceduralRigObject.transform;
			gameObject.transform.localPosition = Vector3.zero;
			CurrentConstraintGroup currentConstraintGroup = new CurrentConstraintGroup
			{
				ConstraintGroupGUID = item.GUID,
				Identifier = item.identifier,
				RootObject = gameObject
			};
			CurrentConstraintGroups.Add(currentConstraintGroup);
			Logger<ProceduralAnimator>.GetLogger()?.LogCharacter(CharacterVisual.CharacterGUID, $"Add constraint group {constraintGroupByGUID.DisplayName} with identifier {item.identifier}", "BuildRig", 262, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\AllSettingClasses\\ProceduralAnimator.cs");
			UnpackHierarchy(currentConstraintGroup, constraintGroupByGUID.ConstraintHierarchy, gameObject.transform);
		}
		_rigBuilder.Build();
		_rigRoot.GetComponent<Animator>().Rebind();
		_constraintGroupsToAdd.Clear();
	}

	public void BuildLookAtRig()
	{
		AnimationConstraintGroup constraintGroupByGUID = Settings.Get<AnimationProceduralConstraints>().GetConstraintGroupByGUID(Settings.Get<Animations>().LookAtConstraintGroup);
		if (constraintGroupByGUID != null)
		{
			UnpackHierarchy(null, constraintGroupByGUID.ConstraintHierarchy, _lookAtRigObject.transform);
			_rigBuilder.Build();
			_rigRoot.GetComponent<Animator>().Rebind();
		}
	}

	public void TestSetWeightsToOne()
	{
		foreach (CurrentConstraintGroup currentConstraintGroup in CurrentConstraintGroups)
		{
			foreach (CurrentConstraint currentConstraint in currentConstraintGroup.CurrentConstraints)
			{
				currentConstraint.Constraint.weight = 1f;
			}
		}
	}

	public void AddConstraintGroup(ulong constraintGroupGUID, ulong identifier)
	{
		_constraintGroupsToAdd.Add((constraintGroupGUID, identifier));
		IsDirty = true;
	}

	public void AddConstraintGroupWithWeights(ulong constraintWithWeightsGUID, ulong uniqueContainerGUID)
	{
		AnimationConstraintGroupsWithWeights constraintGroupWithWeightsByGUID = Settings.Get<AnimationProceduralConstraints>().GetConstraintGroupWithWeightsByGUID(constraintWithWeightsGUID);
		if (constraintGroupWithWeightsByGUID != null)
		{
			_constraintGroupsToAdd.Add((constraintGroupWithWeightsByGUID.ConstraintGroupGUID, uniqueContainerGUID));
			IsDirty = true;
		}
	}

	public void SetLookAtTarget(List<LocatorData> locators, bool isCharacter, ulong overridenLocator = 0uL)
	{
		if (!(_lookAtRig == null))
		{
			ulong lookAtConstraintGroup = Settings.Get<Animations>().LookAtConstraintGroup;
			if (Settings.Get<AnimationProceduralConstraints>().GetConstraintGroupByGUID(lookAtConstraintGroup) != null)
			{
				_ = Settings.Get<Animations>().LookAtDefaultBodyLocator;
				_ = Settings.Get<Animations>().LookAtDefaultItemLocator;
			}
		}
	}

	private void UnpackHierarchy(CurrentConstraintGroup currentConstraintGroup, ConstraintObject[] children, Transform parent)
	{
		foreach (ConstraintObject constraintObject in children)
		{
			GameObject gameObject = new GameObject();
			gameObject.name = constraintObject.DisplayName;
			gameObject.transform.parent = parent;
			gameObject.transform.localPosition = Vector3.zero;
			CurrentConstraint currentConstraint = null;
			switch (constraintObject.Type)
			{
			case ConstraintType.TwoBoneIK:
				currentConstraint = InitTwoBoneIKConstraint(gameObject, constraintObject.TwoBoneIKConstraint);
				break;
			case ConstraintType.ExtractTransform:
				currentConstraint = InitExtractTransformConstraint(gameObject, constraintObject.ExtractTransformConstraint);
				break;
			case ConstraintType.MultiPosition:
				currentConstraint = InitMultiPositionConstraint(gameObject, constraintObject.MultiPositionConstraint);
				break;
			case ConstraintType.ChainIK:
				currentConstraint = InitChainIKConstraint(gameObject, constraintObject.ChainIKConstraint);
				break;
			case ConstraintType.MultiAim:
				currentConstraint = InitMultiAimConstraint(gameObject, constraintObject.MultiAimConstraint);
				break;
			}
			if (currentConstraint != null)
			{
				currentConstraintGroup?.CurrentConstraints.Add(currentConstraint);
			}
			if (constraintObject.Children != null && constraintObject.Children.Length != 0)
			{
				UnpackHierarchy(currentConstraintGroup, constraintObject.Children, gameObject.transform);
			}
		}
	}

	private void UpdatePlantingConstraint(CurrentConstraintGroup currentConstraintGroup)
	{
		foreach (CurrentConstraint currentConstraint in currentConstraintGroup.CurrentConstraints)
		{
			if (currentConstraint.Targets == null)
			{
				continue;
			}
			LocatorWithTransform[] targets = currentConstraint.Targets;
			foreach (LocatorWithTransform locatorWithTransform in targets)
			{
				if (locatorWithTransform.Locator == null || locatorWithTransform.Locator.Type != ConstraintLocatorType.ConstraintName)
				{
					continue;
				}
				foreach (CurrentConstraint currentConstraint2 in currentConstraintGroup.CurrentConstraints)
				{
					if (currentConstraint2.ConstraintName == locatorWithTransform.Locator.ConstraintName && currentConstraint2.Constraint is ExtractTransformConstraint)
					{
						ExtractTransformConstraint extractTransformConstraint = currentConstraint2.Constraint as ExtractTransformConstraint;
						locatorWithTransform.Target.position = extractTransformConstraint.data.position;
						locatorWithTransform.Target.rotation = extractTransformConstraint.data.rotation;
						break;
					}
				}
			}
		}
	}

	public void UpdateMultiAimConstraint(Vector3 targetPosition, float targetWeight, float lerpSpeed)
	{
		foreach (CurrentConstraintGroup currentConstraintGroup in CurrentConstraintGroups)
		{
			foreach (CurrentConstraint currentConstraint in currentConstraintGroup.CurrentConstraints)
			{
				if (currentConstraint.Targets == null)
				{
					continue;
				}
				LocatorWithTransform[] targets = currentConstraint.Targets;
				foreach (LocatorWithTransform locatorWithTransform in targets)
				{
					if (locatorWithTransform.Locator != null && locatorWithTransform.Locator.Type == ConstraintLocatorType.Mouse)
					{
						currentConstraint.Constraint.weight = Mathf.Lerp(currentConstraint.Constraint.weight, 0.35f, lerpSpeed);
						locatorWithTransform.Target.position = targetPosition;
						break;
					}
				}
			}
		}
	}

	public void SetWeight(ulong constraintGroupGUID, ulong identifier, float weight, string constraintName, AnimationRiggingConstraintsWeightFields weightFields)
	{
		for (int i = 0; i < CurrentConstraintGroups.Count; i++)
		{
			CurrentConstraintGroup currentConstraintGroup = CurrentConstraintGroups[i];
			if (currentConstraintGroup.Identifier != identifier || currentConstraintGroup.ConstraintGroupGUID != constraintGroupGUID)
			{
				continue;
			}
			foreach (CurrentConstraint currentConstraint in currentConstraintGroup.CurrentConstraints)
			{
				if (currentConstraint.ConstraintName == constraintName)
				{
					if (weightFields == AnimationRiggingConstraintsWeightFields.GeneralConstraintWeight)
					{
						currentConstraint.Constraint.weight = weight;
					}
					if (weightFields == AnimationRiggingConstraintsWeightFields.TwoBoneIKConstraintTargetPositionWeight)
					{
						(currentConstraint.Constraint as TwoBoneIKConstraint).data.targetPositionWeight = weight;
					}
				}
				if (weightFields == AnimationRiggingConstraintsWeightFields.MultiPositionSourceObjectWeight)
				{
					try
					{
						(currentConstraint.Constraint as MultiPositionConstraint).data.sourceObjects.SetWeight(int.Parse(constraintName), weight);
					}
					catch (Exception)
					{
					}
				}
			}
		}
	}

	public void SetLocators(ulong constraintGroupGUID, ulong identifier, List<LocatorData> locators, LocatorTagOverride[] overrideLocators = null)
	{
		for (int i = 0; i < CurrentConstraintGroups.Count; i++)
		{
			CurrentConstraintGroup currentConstraintGroup = CurrentConstraintGroups[i];
			if (currentConstraintGroup.Identifier != identifier || currentConstraintGroup.ConstraintGroupGUID != constraintGroupGUID)
			{
				continue;
			}
			foreach (CurrentConstraint currentConstraint in currentConstraintGroup.CurrentConstraints)
			{
				foreach (LocatorData locator in locators)
				{
					if (currentConstraint.Targets == null)
					{
						continue;
					}
					LocatorWithTransform[] targets = currentConstraint.Targets;
					foreach (LocatorWithTransform locatorWithTransform in targets)
					{
						if (locatorWithTransform.Locator == null)
						{
							continue;
						}
						ulong characterOrItemLocatorGUID = locatorWithTransform.Locator.GetCharacterOrItemLocatorGUID();
						if (overrideLocators != null)
						{
							foreach (LocatorTagOverride locatorTagOverride in overrideLocators)
							{
								if (locatorTagOverride.OriginalLocator.GetCharacterOrItemLocatorGUID() == locatorWithTransform.Locator.GetCharacterOrItemLocatorGUID())
								{
									characterOrItemLocatorGUID = locatorTagOverride.OverrideLocator.GetCharacterOrItemLocatorGUID();
									break;
								}
							}
						}
						if (locator.TagGUID == characterOrItemLocatorGUID)
						{
							locatorWithTransform.Target.position = locator.Position;
							locatorWithTransform.Target.rotation = locator.Rotation;
						}
					}
				}
			}
		}
	}

	public CurrentConstraint InitChainIKConstraint(GameObject constraintObject, ParaChainIKConstraint chainIKConstraint)
	{
		ChainIKConstraint chainIKConstraint2 = constraintObject.AddComponent<ChainIKConstraint>();
		chainIKConstraint2.Reset();
		chainIKConstraint2.weight = chainIKConstraint.Weight;
		chainIKConstraint2.data.tip = _rigRoot.transform.FindGrandChild(chainIKConstraint.TipBoneName);
		chainIKConstraint2.data.root = _rigRoot.transform.FindGrandChild(chainIKConstraint.RootBoneName);
		GameObject gameObject = new GameObject("Target" + chainIKConstraint.DisplayName);
		gameObject.transform.parent = constraintObject.transform;
		gameObject.transform.localPosition = Vector3.zero;
		chainIKConstraint2.data.target = gameObject.transform;
		chainIKConstraint2.data.chainRotationWeight = chainIKConstraint.ChainPositionWeight;
		chainIKConstraint2.data.tipRotationWeight = chainIKConstraint.TipRotationWeight;
		chainIKConstraint2.data.maxIterations = chainIKConstraint.MaxIterations;
		chainIKConstraint2.data.tolerance = chainIKConstraint.Tolerance;
		CurrentConstraint currentConstraint = new CurrentConstraint();
		currentConstraint.Constraint = chainIKConstraint2;
		currentConstraint.Targets = new LocatorWithTransform[1]
		{
			new LocatorWithTransform
			{
				Target = gameObject.transform,
				Locator = chainIKConstraint.TargetLocator
			}
		};
		currentConstraint.ConstraintName = chainIKConstraint.DisplayName;
		return currentConstraint;
	}

	public CurrentConstraint InitTwoBoneIKConstraint(GameObject constraintObject, ParaTwoBoneIKConstraint twoBoneIKConstraint)
	{
		TwoBoneIKConstraint twoBoneIKConstraint2 = constraintObject.AddComponent<TwoBoneIKConstraint>();
		twoBoneIKConstraint2.Reset();
		twoBoneIKConstraint2.weight = twoBoneIKConstraint.Weight;
		twoBoneIKConstraint2.data.mid = _rigRoot.transform.FindGrandChild(twoBoneIKConstraint.MidBoneName);
		twoBoneIKConstraint2.data.root = _rigRoot.transform.FindGrandChild(twoBoneIKConstraint.RootBoneName);
		twoBoneIKConstraint2.data.tip = _rigRoot.transform.FindGrandChild(twoBoneIKConstraint.TipBoneName);
		twoBoneIKConstraint2.data.hintWeight = 0f;
		GameObject gameObject = new GameObject("Target" + twoBoneIKConstraint.DisplayName);
		gameObject.transform.parent = constraintObject.transform;
		gameObject.transform.localPosition = Vector3.zero;
		twoBoneIKConstraint2.data.target = gameObject.transform;
		twoBoneIKConstraint2.data.targetPositionWeight = twoBoneIKConstraint.TargetPositionWeight;
		twoBoneIKConstraint2.data.targetRotationWeight = twoBoneIKConstraint.TargetRotationWeight;
		CurrentConstraint currentConstraint = new CurrentConstraint();
		currentConstraint.Constraint = twoBoneIKConstraint2;
		currentConstraint.Targets = new LocatorWithTransform[1]
		{
			new LocatorWithTransform
			{
				Target = gameObject.transform,
				Locator = twoBoneIKConstraint.TargetLocator
			}
		};
		currentConstraint.ConstraintName = twoBoneIKConstraint.DisplayName;
		return currentConstraint;
	}

	public CurrentConstraint InitMultiPositionConstraint(GameObject constraintObject, ParaMultiPositionConstraint multiPositionConstraint)
	{
		MultiPositionConstraint multiPositionConstraint2 = constraintObject.AddComponent<MultiPositionConstraint>();
		multiPositionConstraint2.Reset();
		multiPositionConstraint2.weight = multiPositionConstraint.Weight;
		multiPositionConstraint2.data.constrainedXAxis = multiPositionConstraint.ConstrainedAxes.x;
		multiPositionConstraint2.data.constrainedYAxis = multiPositionConstraint.ConstrainedAxes.y;
		multiPositionConstraint2.data.constrainedZAxis = multiPositionConstraint.ConstrainedAxes.z;
		multiPositionConstraint2.data.constrainedObject = _rigRoot.transform.FindGrandChild(multiPositionConstraint.ConstrainedBoneName);
		WeightedTransformArray sourceObjects = default(WeightedTransformArray);
		List<LocatorWithTransform> list = new List<LocatorWithTransform>();
		if (multiPositionConstraint != null && multiPositionConstraint.SourceObjects != null)
		{
			for (int i = 0; i < multiPositionConstraint.SourceObjects.Length; i++)
			{
				ConstraintLocator locator = multiPositionConstraint.SourceObjects[i];
				GameObject gameObject = new GameObject("Target" + multiPositionConstraint.DisplayName);
				gameObject.transform.parent = constraintObject.transform;
				gameObject.transform.localPosition = Vector3.zero;
				sourceObjects.Add(new WeightedTransform(gameObject.transform, 1f));
				list.Add(new LocatorWithTransform
				{
					Target = gameObject.transform,
					Locator = locator
				});
			}
		}
		multiPositionConstraint2.data.sourceObjects = sourceObjects;
		return new CurrentConstraint
		{
			Constraint = multiPositionConstraint2,
			Targets = list.ToArray(),
			ConstraintName = multiPositionConstraint.DisplayName
		};
	}

	public CurrentConstraint InitExtractTransformConstraint(GameObject constraintObject, ParaExtractTransformConstraint extractTransformConstraint)
	{
		ExtractTransformConstraint extractTransformConstraint2 = constraintObject.AddComponent<ExtractTransformConstraint>();
		extractTransformConstraint2.Reset();
		extractTransformConstraint2.weight = extractTransformConstraint.Weight;
		extractTransformConstraint2.data.bone = _rigRoot.transform.FindGrandChild(extractTransformConstraint.BoneName);
		extractTransformConstraint2.data.position = extractTransformConstraint.Position;
		extractTransformConstraint2.data.rotation = Quaternion.Euler(extractTransformConstraint.Rotation);
		List<LocatorWithTransform> list = new List<LocatorWithTransform>();
		ConstraintLocator offsetCurrentTarget = extractTransformConstraint.OffsetCurrentTarget;
		GameObject gameObject = new GameObject("Target" + extractTransformConstraint.DisplayName);
		gameObject.transform.parent = constraintObject.transform;
		gameObject.transform.localPosition = Vector3.zero;
		extractTransformConstraint2.data.OffsetItemTarget = gameObject.transform;
		list.Add(new LocatorWithTransform
		{
			Target = gameObject.transform,
			Locator = offsetCurrentTarget
		});
		ConstraintLocator offsetReferenceBodyTarget = extractTransformConstraint.OffsetReferenceBodyTarget;
		GameObject gameObject2 = new GameObject("Target Reference" + extractTransformConstraint.DisplayName);
		gameObject2.transform.parent = constraintObject.transform;
		gameObject2.transform.localPosition = Vector3.zero;
		extractTransformConstraint2.data.OffsetReferenceBodyTarget = gameObject2.transform;
		list.Add(new LocatorWithTransform
		{
			Target = gameObject2.transform,
			Locator = offsetReferenceBodyTarget
		});
		return new CurrentConstraint
		{
			Constraint = extractTransformConstraint2,
			Targets = list.ToArray(),
			ConstraintName = extractTransformConstraint.DisplayName
		};
	}

	public CurrentConstraint InitMultiAimConstraint(GameObject constraintObject, ParaMultiAimConstraint multiAimConstraint)
	{
		MultiAimConstraint multiAimConstraint2 = constraintObject.AddComponent<MultiAimConstraint>();
		multiAimConstraint2.Reset();
		multiAimConstraint2.weight = multiAimConstraint.Weight;
		multiAimConstraint2.data.constrainedObject = _rigRoot.transform.FindGrandChild(multiAimConstraint.ConstrainedBoneName);
		multiAimConstraint2.data.aimAxis = (MultiAimConstraintData.Axis)multiAimConstraint.AimAxis;
		multiAimConstraint2.data.upAxis = (MultiAimConstraintData.Axis)multiAimConstraint.UpAxis;
		multiAimConstraint2.data.worldUpType = (MultiAimConstraintData.WorldUpType)multiAimConstraint.WorldUpType;
		multiAimConstraint2.data.worldUpAxis = (MultiAimConstraintData.Axis)multiAimConstraint.WorldUpAxis;
		WeightedTransformArray sourceObjects = default(WeightedTransformArray);
		List<LocatorWithTransform> list = new List<LocatorWithTransform>();
		for (int i = 0; i < multiAimConstraint.SourceObjects.Length; i++)
		{
			ConstraintLocator locator = multiAimConstraint.SourceObjects[i];
			GameObject gameObject = new GameObject("Target" + multiAimConstraint.DisplayName);
			gameObject.transform.parent = constraintObject.transform;
			gameObject.transform.localPosition = Vector3.zero;
			sourceObjects.Add(new WeightedTransform(gameObject.transform, 1f));
			list.Add(new LocatorWithTransform
			{
				Target = gameObject.transform,
				Locator = locator
			});
		}
		multiAimConstraint2.data.sourceObjects = sourceObjects;
		multiAimConstraint2.data.maintainOffset = multiAimConstraint.MaintainRotationOffset;
		multiAimConstraint2.data.offset = multiAimConstraint.Offset;
		multiAimConstraint2.data.constrainedXAxis = multiAimConstraint.ConstrainedAxes.x;
		multiAimConstraint2.data.constrainedYAxis = multiAimConstraint.ConstrainedAxes.y;
		multiAimConstraint2.data.constrainedZAxis = multiAimConstraint.ConstrainedAxes.z;
		multiAimConstraint2.data.limits = new Vector2(multiAimConstraint.MinLimit, multiAimConstraint.MaxLimit);
		return new CurrentConstraint
		{
			Constraint = multiAimConstraint2,
			Targets = list.ToArray(),
			ConstraintName = multiAimConstraint.DisplayName
		};
	}
}
