using Pea.Entity;
using System.Collections.Generic;

namespace Pea.Population.Reduction
{
	public class TournamentLoserComparer : IComparer<EntityBase>
	{
		public int Compare(EntityBase x, EntityBase y)
		{
			return x.TournamentLoser.CompareTo(y.TournamentLoser);
		}
	}
}
