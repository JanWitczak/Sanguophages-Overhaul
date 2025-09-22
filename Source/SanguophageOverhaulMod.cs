using UnityEngine;
using Verse;
using RimWorld;
using System.Collections.Generic;
using System;

namespace SanguophageOverhaul
{
	public class Sanguophage : Mod
	{
		public static SanguophageSettings Settings;
		public Sanguophage(ModContentPack content) : base(content)
		{
			Settings = GetSettings<SanguophageSettings>();
		}
		public override void DoSettingsWindowContents(Rect inRect)
		{
			UInt16 toggleCheck = HashValueCheck();
			int metabolicAdjustment = 0;
			if (Settings.AddSterileSanguophages) metabolicAdjustment += SanguophageDefsOf.Sterile.biostatMet;
			if (Settings.UpgradeAggresiveSanguophages) metabolicAdjustment += SanguophageDefsOf.Aggression_HyperAggressive.biostatMet - SanguophageDefsOf.Aggression_Aggressive.biostatMet;
			if (Settings.UpgradeSunlightSensitiveSanguophages) metabolicAdjustment += SanguophageDefsOf.UVSensitivity_Intense.biostatMet - SanguophageDefsOf.UVSensitivity_Mild.biostatMet;
			if (Settings.AddPainlessSanguophages) metabolicAdjustment += SanguophageDefsOf.Pain_Reduced.biostatMet;
			if (Settings.AddStrongStomachSanguophages) metabolicAdjustment += SanguophageDefsOf.StrongStomach.biostatMet;
			if (!Settings.KeepQuickSanguophages) metabolicAdjustment -= SanguophageDefsOf.MoveSpeed_Quick.biostatMet;
			if (!Settings.KeepPsychicSanguophages) metabolicAdjustment -= SanguophageDefsOf.PsychicAbility_Enhanced.biostatMet;
			Listing_Standard settingsMenu = new Listing_Standard();
			settingsMenu.Begin(inRect);
			settingsMenu.CheckboxLabeled("NoCure".Translate(), ref Settings.NoCure);
			settingsMenu.CheckboxLabeled("Cannibalism".Translate(), ref Settings.Cannibalism);
			settingsMenu.CheckboxLabeled("DynamicUndeath".Translate(), ref Settings.DynamicUndeath);
			settingsMenu.GapLine();
			if (Current.Game == null)
			{
				settingsMenu.CheckboxLabeled("ValidateGenes".Translate(), ref Settings.ValidateGenes);
				settingsMenu.GapLine();
				settingsMenu.CheckboxLabeled("AggresiveSanguophages".Translate(), ref Settings.UpgradeAggresiveSanguophages);
				settingsMenu.CheckboxLabeled("SunlightSensitiveSanguophages".Translate(), ref Settings.UpgradeSunlightSensitiveSanguophages);
				settingsMenu.CheckboxLabeled("SterileSanguophages".Translate(), ref Settings.AddSterileSanguophages);
				settingsMenu.CheckboxLabeled("PainlessSanguophages".Translate(), ref Settings.AddPainlessSanguophages);
				settingsMenu.CheckboxLabeled("StrongStomachSanguophages".Translate(), ref Settings.AddStrongStomachSanguophages);
				settingsMenu.CheckboxLabeled("QuickSanguophages".Translate(), ref Settings.KeepQuickSanguophages);
				settingsMenu.CheckboxLabeled("PsychicSanguophages".Translate(), ref Settings.KeepPsychicSanguophages);
				settingsMenu.LabelDouble(null, "GeneAdjustmentsNet".Translate() + ": " + metabolicAdjustment);
			}
			else
			{
				settingsMenu.Label("ValidateGenesNotInGame".Translate());
			}
			settingsMenu.End();
			if (toggleCheck != HashValueCheck())
			{
				Log.Message("Sanguophage: Updating xenotype gene lists.");
				SanguophageGenePatcher.PatchXenotypes();
			}
		}
		public override string SettingsCategory()
		{
			return "Sanguophage: The Overhaul";
		}
		public static bool XenogermIsVampire(GeneSet genes)
		{
			if (Settings.DynamicUndeath)
			{
				if (genes.GenesListForReading.Contains(SanguophageDefsOf.Deathless) && genes.GenesListForReading.Contains(SanguophageDefsOf.Deathrest)) return true;
				else return false;
			}
			else
			{
				return false;
			}
		}
		public static bool XenotypeIsVampire(Pawn_GeneTracker genes)
		{
			if (Settings.DynamicUndeath)
			{
				if (genes.HasXenogene(SanguophageDefsOf.Deathless) && genes.HasXenogene(SanguophageDefsOf.Deathrest)) return true;
				else return false;
			}
			else return StandardXenotypeIsVampire(genes.Xenotype);
		}

		public static bool StandardXenotypeIsVampire(XenotypeDef xenotypeDef)
		{
			if (xenotypeDef == XenotypeDefOf.Sanguophage) return true;
			if (ModLister.HasActiveModWithName("Vanilla Races Expanded - Sanguophage"))
			{
				if (xenotypeDef.defName == "VRE_Strigoi" ||
					xenotypeDef.defName == "VRE_Ekkimian" ||
					xenotypeDef.defName == "VRE_Bruxa") return true;
			}
			return false;
		}

		private UInt16 HashValueCheck()
		{
			UInt16 hash = 0;
			if (Settings.AddSterileSanguophages) hash += 0x01;
			if (Settings.UpgradeAggresiveSanguophages) hash += 0x02;
			if (Settings.UpgradeSunlightSensitiveSanguophages) hash += 0x04;
			if (Settings.AddPainlessSanguophages) hash += 0x08;
			if (Settings.AddStrongStomachSanguophages) hash += 0x10;
			if (Settings.KeepQuickSanguophages) hash += 0x20;
			if (Settings.KeepPsychicSanguophages) hash += 0x40;
			return hash;
		}
	}

	public class SanguophageSettings : ModSettings
	{
		public bool NoCure = true;
		public bool ValidateGenes = true;
		public bool Cannibalism = true;
		public bool DynamicUndeath = false;

		public bool AddSterileSanguophages = false;
		public bool AddPainlessSanguophages = false;
		public bool AddStrongStomachSanguophages = false;
		public bool UpgradeAggresiveSanguophages = false;
		public bool UpgradeSunlightSensitiveSanguophages = false;
		public bool KeepQuickSanguophages = true;
		public bool KeepPsychicSanguophages = true;
		public override void ExposeData()
		{
			Scribe_Values.Look(ref NoCure, "NoCure", defaultValue: true);
			Scribe_Values.Look(ref ValidateGenes, "ValidateGenes", defaultValue: true);
			Scribe_Values.Look(ref DynamicUndeath, "DynamicUndeath", defaultValue: false);
			Scribe_Values.Look(ref Cannibalism, "Cannibalism", defaultValue: true);
			Scribe_Values.Look(ref AddSterileSanguophages, "FertileSanguophages", defaultValue: false);
			Scribe_Values.Look(ref AddPainlessSanguophages, "PainlessSanguophages", defaultValue: false);
			Scribe_Values.Look(ref AddStrongStomachSanguophages, "StrongStomachSanguophages", defaultValue: false);
			Scribe_Values.Look(ref UpgradeAggresiveSanguophages, "AggresiveSanguophages", defaultValue: false);
			Scribe_Values.Look(ref UpgradeSunlightSensitiveSanguophages, "SunlightSensitiveSanguophages", defaultValue: false);
			Scribe_Values.Look(ref KeepQuickSanguophages, "KeepQuickSanguophages", defaultValue: true);
			Scribe_Values.Look(ref KeepPsychicSanguophages, "KeepPsychicSanguophages", defaultValue: true);
		}
	}

	[DefOf]
	public static class SanguophageDefsOf
	{
		public static XenotypeDef Sanguophage;
		public static GeneDef Deathless;
		public static GeneDef Deathrest;

		public static GeneDef Sterile;
		public static GeneDef Aggression_Aggressive;
		public static GeneDef Aggression_HyperAggressive;
		public static GeneDef UVSensitivity_Mild;
		public static GeneDef UVSensitivity_Intense;
		public static GeneDef Pain_Reduced;
		public static GeneDef StrongStomach;
		public static GeneDef PsychicAbility_Enhanced;
		public static GeneDef MoveSpeed_Quick;

		public static JobDef Cannibalize;
		static SanguophageDefsOf()
		{
			DefOfHelper.EnsureInitializedInCtor(typeof(SanguophageDefsOf));
		}
	}

	[StaticConstructorOnStartup]
	public static class SanguophageGenePatcher
	{
		private static Dictionary<string, HashSet<string>> originalGenes = new Dictionary<string, HashSet<string>>();

		static SanguophageGenePatcher()
		{
			PatchXenotypes();
		}

		public static void PatchXenotypes()
		{
			PatchXenotype("Sanguophage");
			if (ModLister.HasActiveModWithName("Vanilla Races Expanded - Sanguophage"))
			{
				PatchXenotype("VRE_Strigoi");
				PatchXenotype("VRE_Ekkimian");
				PatchXenotype("VRE_Bruxa");
			}
		}

		private static void PatchXenotype(string name)
		{
			XenotypeDef xenotype = DefDatabase<XenotypeDef>.GetNamed(name);
			if (DefDatabase<XenotypeDef>.GetNamed(name) == null) return;

			if (!originalGenes.ContainsKey(name))
			{
				originalGenes.Add(name, new HashSet<string>());
				if (xenotype.AllGenes.Contains(SanguophageDefsOf.Sterile))
				{
					originalGenes[name].Add(SanguophageDefsOf.Sterile.defName);
				}
				if (xenotype.AllGenes.Contains(SanguophageDefsOf.Aggression_Aggressive))
				{
					originalGenes[name].Add(SanguophageDefsOf.Aggression_Aggressive.defName);
				}
				if (xenotype.AllGenes.Contains(SanguophageDefsOf.UVSensitivity_Mild))
				{
					originalGenes[name].Add(SanguophageDefsOf.UVSensitivity_Mild.defName);
				}
				if (xenotype.AllGenes.Contains(SanguophageDefsOf.Pain_Reduced))
				{
					originalGenes[name].Add(SanguophageDefsOf.Pain_Reduced.defName);
				}
				if (xenotype.AllGenes.Contains(SanguophageDefsOf.StrongStomach))
				{
					originalGenes[name].Add(SanguophageDefsOf.StrongStomach.defName);
				}
				if (xenotype.AllGenes.Contains(SanguophageDefsOf.MoveSpeed_Quick))
				{
					originalGenes[name].Add(SanguophageDefsOf.MoveSpeed_Quick.defName);
				}
				if (xenotype.AllGenes.Contains(SanguophageDefsOf.PsychicAbility_Enhanced))
				{
					originalGenes[name].Add(SanguophageDefsOf.PsychicAbility_Enhanced.defName);
				}
			}

			// Gene upgrades.
			// Upgrade the genes if setting is enabled, downgrade if setting is disabled and the lesser gene was present originally.
			if (Sanguophage.Settings.UpgradeAggresiveSanguophages && xenotype.AllGenes.Contains(SanguophageDefsOf.Aggression_Aggressive))
			{
				xenotype.AllGenes.Remove(SanguophageDefsOf.Aggression_Aggressive);
				xenotype.AllGenes.Add(SanguophageDefsOf.Aggression_HyperAggressive);
			}
			else if (!Sanguophage.Settings.UpgradeAggresiveSanguophages && xenotype.AllGenes.Contains(SanguophageDefsOf.Aggression_HyperAggressive) && originalGenes[name].Contains(SanguophageDefsOf.Aggression_Aggressive.defName))
			{
				xenotype.AllGenes.Remove(SanguophageDefsOf.Aggression_HyperAggressive);
				xenotype.AllGenes.Add(SanguophageDefsOf.Aggression_Aggressive);
			}

			if (Sanguophage.Settings.UpgradeSunlightSensitiveSanguophages && xenotype.AllGenes.Contains(SanguophageDefsOf.UVSensitivity_Mild))
			{
				xenotype.AllGenes.Remove(SanguophageDefsOf.UVSensitivity_Mild);
				xenotype.AllGenes.Add(SanguophageDefsOf.UVSensitivity_Intense);
			}
			else if (!Sanguophage.Settings.UpgradeSunlightSensitiveSanguophages && xenotype.AllGenes.Contains(SanguophageDefsOf.UVSensitivity_Intense) && originalGenes[name].Contains(SanguophageDefsOf.UVSensitivity_Mild.defName))
			{
				xenotype.AllGenes.Remove(SanguophageDefsOf.UVSensitivity_Intense);
				xenotype.AllGenes.Add(SanguophageDefsOf.UVSensitivity_Mild);
			}

			// Gene additions
			// Add the gene if setting is enabled, remove if setting is disabled and gene was not present originally.
			if (Sanguophage.Settings.AddSterileSanguophages && !xenotype.AllGenes.Contains(SanguophageDefsOf.Sterile))
			{
				xenotype.AllGenes.Add(SanguophageDefsOf.Sterile);
			}
			else if (Sanguophage.Settings.AddSterileSanguophages && xenotype.AllGenes.Contains(SanguophageDefsOf.Sterile) && !originalGenes[name].Contains(SanguophageDefsOf.Sterile.defName))
			{
				xenotype.AllGenes.Remove(SanguophageDefsOf.Sterile);
			}

			if (Sanguophage.Settings.AddPainlessSanguophages && !xenotype.AllGenes.Contains(SanguophageDefsOf.Pain_Reduced))
			{
				xenotype.AllGenes.Add(SanguophageDefsOf.Pain_Reduced);
			}
			else if (!Sanguophage.Settings.AddPainlessSanguophages && xenotype.AllGenes.Contains(SanguophageDefsOf.Pain_Reduced) && !originalGenes[name].Contains(SanguophageDefsOf.Pain_Reduced.defName))
			{
				xenotype.AllGenes.Remove(SanguophageDefsOf.Pain_Reduced);
			}

			if (Sanguophage.Settings.AddStrongStomachSanguophages && !xenotype.AllGenes.Contains(SanguophageDefsOf.StrongStomach))
			{
				xenotype.AllGenes.Add(SanguophageDefsOf.StrongStomach);
			}
			else if (!Sanguophage.Settings.AddStrongStomachSanguophages && xenotype.AllGenes.Contains(SanguophageDefsOf.StrongStomach) && !originalGenes[name].Contains(SanguophageDefsOf.StrongStomach.defName))
			{
				xenotype.AllGenes.Remove(SanguophageDefsOf.StrongStomach);
			}

			// Gene removals
			// Remove the gene if setting is disabled, otherwise restore if it was originally present.
			if (Sanguophage.Settings.KeepQuickSanguophages && !xenotype.AllGenes.Contains(SanguophageDefsOf.MoveSpeed_Quick) && originalGenes[name].Contains(SanguophageDefsOf.MoveSpeed_Quick.defName))
			{
				xenotype.AllGenes.Add(SanguophageDefsOf.MoveSpeed_Quick);
			}
			else if (!Sanguophage.Settings.KeepQuickSanguophages && xenotype.AllGenes.Contains(SanguophageDefsOf.MoveSpeed_Quick))
			{
				xenotype.AllGenes.Remove(SanguophageDefsOf.MoveSpeed_Quick);
			}

			if (Sanguophage.Settings.KeepPsychicSanguophages && !xenotype.AllGenes.Contains(SanguophageDefsOf.PsychicAbility_Enhanced) && originalGenes[name].Contains(SanguophageDefsOf.PsychicAbility_Enhanced.defName))
			{
				xenotype.AllGenes.Add(SanguophageDefsOf.PsychicAbility_Enhanced);
			}
			else if (!Sanguophage.Settings.KeepPsychicSanguophages && xenotype.AllGenes.Contains(SanguophageDefsOf.PsychicAbility_Enhanced))
			{
				xenotype.AllGenes.Remove(SanguophageDefsOf.PsychicAbility_Enhanced);
			}

			GeneUtility.SortGeneDefs(xenotype.AllGenes);
		}
	}
}