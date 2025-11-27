using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Popsicle
{
	// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
	public class Popsicle : Mod
	{
		public override void Load()
		{
			On_Projectile.AI += On_ProjectileOnAI;
			On_NPC.AI += On_NPCOnAI;
			On_Main.Draw += On_MainOnDraw;
		}

		private void On_MainOnDraw(On_Main.orig_Draw orig, Main self, GameTime gameTime)
		{
			orig(self, gameTime);
		}

		private void On_NPCOnAI(On_NPC.orig_AI orig, NPC self)
		{
			orig(self);
		}

		private void On_ProjectileOnAI(On_Projectile.orig_AI orig, Projectile self)
		{
			orig(self);
		}
	}
}
