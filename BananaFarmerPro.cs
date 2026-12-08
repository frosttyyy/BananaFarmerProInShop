using System.Linq;
using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.TowerSets;
using Il2CppAssets.Scripts.Unity;
using MelonLoader;
using ModHelperData = BananaFarmerPro.ModHelperData;

[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]
[assembly: MelonColor(255, 100, 200, 255)]
[assembly: MelonAuthorColor(255, 100, 200, 255)]
[assembly: MelonInfo(typeof(BananaFarmerPro.BananaFarmerMod), ModHelperData.Name, ModHelperData.Version, ModHelperData.Author)]

namespace BananaFarmerPro
{
    public class BananaFarmerMod : BloonsTD6Mod
    {
        public class BananaFarmerProShop : ModTower
        {
            public override string Name => "BananaFarmerProShop";
            public override string DisplayName => "Banana Farmer Pro";
            public override string Description => "Collects bananas from Banana Farms. Can be upgraded along official Pro paths.";
            public override TowerSet TowerSet => TowerSet.Support;
            public override string BaseTower => "BananaFarmerPro";
            public override int Cost => 0;

            public override int TopPathUpgrades => 3;
            public override int MiddlePathUpgrades => 3;
            public override int BottomPathUpgrades => 3;

            public override bool IsValidCrosspath(params int[] tiers)
            {
                if (ModHelper.HasMod("Ultimate Crosspathing")) return base.IsValidCrosspath(tiers);
                int pathsUsed = tiers.Count(t => t > 0);
                int maxTier = tiers.Max();
                int secondHighest = tiers.OrderByDescending(t => t).Skip(1).First();
                return pathsUsed <= 2 && maxTier <= 3 && secondHighest <= 1;
            }

            public override void ModifyBaseTowerModel(TowerModel towerModel)
            {
                var basePro = Game.instance.model.GetTowerFromId("BananaFarmerPro");
                towerModel.display = basePro.display;
                towerModel.icon = basePro.icon;
                towerModel.portrait = basePro.portrait;
                towerModel.instaIcon = basePro.instaIcon;
            }
        }

        public abstract class ProCloneUpgrade : ModUpgrade<BananaFarmerProShop>
        {
            protected abstract string ProTowerId { get; }

            public override void ApplyUpgrade(TowerModel towerModel)
            {
                var proTier = Game.instance.model.GetTowerFromId(ProTowerId).Duplicate();
                towerModel.behaviors = proTier.behaviors;
                towerModel.range = proTier.range;
                towerModel.display = proTier.display;
                towerModel.isGlobalRange = proTier.isGlobalRange;
                towerModel.targetTypes = proTier.targetTypes;
                towerModel.towerSelectionMenuThemeId = proTier.towerSelectionMenuThemeId;
            }
        }

        // Top Path: Banana Vacuum ($200), Banana Peels ($600), Robo Farmer ($2,000)
        public class Top1 : ProCloneUpgrade
        {
            public override int Path => TOP;
            public override int Tier => 1;
            public override int Cost => 200;
            public override string DisplayName => "Banana Vacuum";
            public override string Description => "Banana Farmers have more range and collect bananas faster!";
            public override string Icon => "top1";
            protected override string ProTowerId => "BananaFarmerPro-100";
        }
        public class Top2 : ProCloneUpgrade
        {
            public override int Path => TOP;
            public override int Tier => 2;
            public override int Cost => 600;
            public override string DisplayName => "Banana Peels";
            public override string Description => "Collected Bananas occasionally drop peels to blowback bloons & remove Regrow.";
            public override string Icon => "top2";
            protected override string ProTowerId => "BananaFarmerPro-200";
        }
        public class Top3 : ProCloneUpgrade
        {
            public override int Path => TOP;
            public override int Tier => 3;
            public override int Cost => 2000;
            public override string DisplayName => "Robo Farmer";
            public override string Description => "Gathers all your Bananas, from everywhere!";
            public override string Icon => "top3";
            protected override string ProTowerId => "BananaFarmerPro-300";
        }

        // Middle Path: Camo Bananas ($900), Regrow Bananas ($1,200), Banana Intelligence Bureau ($5,000)
        public class Mid1 : ProCloneUpgrade
        {
            public override int Path => MIDDLE;
            public override int Tier => 1;
            public override int Cost => 900;
            public override string DisplayName => "Camo Bananas";
            public override string Description => "Banana Farmer can see previously unseen Camo Bananas.";
            public override string Icon => "mid1";
            protected override string ProTowerId => "BananaFarmerPro-010";
        }
        public class Mid2 : ProCloneUpgrade
        {
            public override int Path => MIDDLE;
            public override int Tier => 2;
            public override int Cost => 1200;
            public override string DisplayName => "Regrow Bananas";
            public override string Description => "Banana Farmer can target a Banana Farm to produce Regrow Bananas occasionally.";
            public override string Icon => "mid2";
            protected override string ProTowerId => "BananaFarmerPro-020";
        }
        public class Mid3 : ProCloneUpgrade
        {
            public override int Path => MIDDLE;
            public override int Tier => 3;
            public override int Cost => 5000;
            public override string DisplayName => "Banana Intelligence Bureau";
            public override string Description => "All Banana Farms in radius occasionally produce Regrow and Camo Bananas. Targeted Farm always produces Regrow Bananas.";
            public override string Icon => "mid3";
            protected override string ProTowerId => "BananaFarmerPro-030";
        }

        // Bottom Path: Adaptive Workers ($650), Monkey Banker ($800), Banana Financier ($3,000)
        public class Bot1 : ProCloneUpgrade
        {
            public override int Path => BOTTOM;
            public override int Tier => 1;
            public override int Cost => 650;
            public override string DisplayName => "Adaptive Workers";
            public override string Description => "Additional Adaptive Farmers increase sell value, and reduce upgrade cost (up to Tier 3) of Banana Farms in radius.";
            public override string Icon => "bottom1";
            protected override string ProTowerId => "BananaFarmerPro-001";
        }
        public class Bot2 : ProCloneUpgrade
        {
            public override int Path => BOTTOM;
            public override int Tier => 2;
            public override int Cost => 800;
            public override string DisplayName => "Monkey Banker";
            public override string Description => "Increases Bank income in radius and collects Bank money when full.";
            public override string Icon => "bottom2";
            protected override string ProTowerId => "BananaFarmerPro-002";
        }
        public class Bot3 : ProCloneUpgrade
        {
            public override int Path => BOTTOM;
            public override int Tier => 3;
            public override int Cost => 3000;
            public override string DisplayName => "Banana Financier";
            public override string Description => "Increase debt but automatically invest cash in empty Monkey Banks.";
            public override string Icon => "bottom3";
            protected override string ProTowerId => "BananaFarmerPro-003";
        }
    }
}
