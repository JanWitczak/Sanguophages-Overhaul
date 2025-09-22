using System.Collections.Generic;
using Verse;
using RimWorld;

namespace SanguophageOverhaul
{
	public class GenesValidator : GameComponent
	{
		Game game => Current.Game;
		public GenesValidator(Game game)
		{
		}
		public override void LoadedGame()
		{
			if (Sanguophage.Settings.ValidateGenes)
			{
				foreach (Map map in game.Maps)
				{
					foreach (Pawn pawn in map.mapPawns.AllPawns)
					{
						ValidatePawnGenes(pawn);
					}
				}
				foreach (Pawn pawn in game.World.worldPawns.AllPawnsAlive)
				{
					ValidatePawnGenes(pawn);
				}
			}
		}
		private void ValidatePawnGenes(Pawn pawn)
		{
			if (pawn.genes != null && Sanguophage.StandardXenotypeIsVampire(pawn.genes.Xenotype))
			{
				List<string> genesToAdd = new List<string>();
				foreach (GeneDef xenotypeGene in pawn.genes.Xenotype.AllGenes)
				{
					bool hasGene = false;
					foreach (Gene pawnGene in pawn.genes.Xenogenes)
					{
						if (pawnGene.def == xenotypeGene)
						{
							hasGene = true;
							break;
						}
					}
					if (!hasGene)
					{
						pawn.genes.AddGene(xenotypeGene, true);
						genesToAdd.Add(xenotypeGene.defName);
					}
				}
				List<Gene> genesToRemove = new List<Gene>();
				foreach (Gene pawnGene in pawn.genes.Xenogenes)
				{
					if (!pawn.genes.Xenotype.genes.Contains(pawnGene.def))
					{
						genesToRemove.Add(pawnGene);
					}
				}
				foreach (Gene gene in genesToRemove)
				{
					pawn.genes.RemoveGene(gene);
				}
				if (genesToAdd.Count > 0 || genesToRemove.Count > 0)
				{
					Log.Warning($"[Sanguophage Overhaul] Validated genes for pawn {pawn.Name}. Added genes: {string.Join(", ", genesToAdd)}. Removed genes: {string.Join(", ", genesToRemove.ConvertAll(g => g.def.defName))}.");
				}
			}
		}
	}
}