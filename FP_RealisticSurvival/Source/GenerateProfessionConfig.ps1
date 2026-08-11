$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot

function Profession {
	param(
		[string]$Id,
		[string]$English,
		[string]$Portuguese,
		[string]$Icon,
		[string]$EnglishDescription,
		[string]$PortugueseDescription,
		[string]$BonusTags,
		[string]$BonusEffect,
		[hashtable]$Unlocks,
		[string[]]$QualityItems
	)

	[pscustomobject]@{
		Id = $Id
		English = $English
		Portuguese = $Portuguese
		Icon = $Icon
		EnglishDescription = $EnglishDescription
		PortugueseDescription = $PortugueseDescription
		BonusTags = $BonusTags
		BonusEffect = $BonusEffect
		Unlocks = $Unlocks
		QualityItems = $QualityItems
	}
}

$professions = @(
	(Profession "fpMiner" "Miner" "Minerador" "fp_profession_miner" "Mine stone, ore and soil to improve extraction and tool crafting." "Minere pedra, minerios e solo para melhorar extracao e fabricacao de ferramentas." "miningTool" "harvest" @{
		1 = "meleeToolShovelT0StoneShovel"
		2 = "meleeToolPickT1IronPickaxe,meleeToolShovelT1IronShovel,modMeleeGraveDigger"
		3 = "meleeToolPickT2SteelPickaxe,meleeToolShovelT2SteelShovel,modMeleeBunkerBuster"
		4 = "modMeleeIronBreaker,resourceRockSmallBundle,resourceScrapIronBundle"
		5 = "meleeToolPickT3Auger,resourceOilShaleBundle,resourcePotassiumNitratePowderBundle"
		6 = "resourceLeadBundle,resourceCoalBundle,resourceScrapBrassBundle,modMeleeDiamondTip"
	} @("meleeToolShovelT0StoneShovel","meleeToolPickT1IronPickaxe","meleeToolShovelT1IronShovel","meleeToolPickT2SteelPickaxe","meleeToolShovelT2SteelShovel","meleeToolPickT3Auger")),

	(Profession "fpLumberjack" "Lumberjack" "Lenhador" "fp_profession_lumberjack" "Cut trees and stumps to improve axes and powered saws." "Corte arvores e tocos para melhorar machados e serras motorizadas." "axe,chainsaw" "harvest" @{
		1 = "meleeToolRepairT0StoneAxe,resourceWoodBundle"
		2 = "meleeToolAxeT1IronFireaxe,modMeleeWoodSplitter"
		3 = "meleeToolAxeT2SteelAxe,modMeleeFiremansAxeMod"
		4 = "modFuelTankSmall"
		5 = "meleeToolAxeT3Chainsaw,modFuelTankLarge"
		6 = ""
	} @("meleeToolRepairT0StoneAxe","meleeToolAxeT1IronFireaxe","meleeToolAxeT2SteelAxe","meleeToolAxeT3Chainsaw")),

	(Profession "fpGunslinger" "Gunslinger" "Pistoleiro" "fp_profession_gunslinger" "Kill with pistols and revolvers to master sidearms and their ammunition." "Mate com pistolas e revolveres para dominar armas curtas e suas municoes." "handgunSkill" "combat" @{
		1 = "gunHandgunT0PipePistol,ammo9mmBulletBall,ammo44MagnumBulletBall"
		2 = "gunHandgunT1Pistol"
		3 = "gunHandgunT2Magnum44,ammo44MagnumBulletHP,modGunTriggerGroupSemi"
		4 = "gunHandgunT3DesertVulture,ammo9mmBulletHP,modGunLaserSight"
		5 = "ammo9mmBulletAP,ammo44MagnumBulletAP"
		6 = "ammoBundle9mmBulletBall,ammoBundle9mmBulletHP,ammoBundle9mmBulletAP,ammoBundle44MagnumBulletBall,ammoBundle44MagnumBulletHP,ammoBundle44MagnumBulletAP"
	} @("gunHandgunT0PipePistol","gunHandgunT1Pistol","gunHandgunT2Magnum44","gunHandgunT3DesertVulture")),

	(Profession "fpSmg" "Submachine Gunner" "Atirador de Submetralhadora" "fp_profession_smg" "Kill with the SMG-5 to gain stronger handling bonuses and dedicated modifications." "Mate com a SMG-5 para ganhar bonus maiores de controle e modificacoes dedicadas." "9mmGun" "smg" @{
		1 = "gunHandgunT3SMG5"
		2 = "modGunRetractingStock"
		3 = "modGunMagazineExtender,modGunTriggerGroupBurst3"
		4 = "modGunForegrip"
		5 = "modGunDrumMagazineExtender,modGunTriggerGroupAutomatic"
		6 = "modArmorBandolier"
	} @("gunHandgunT3SMG5")),

	(Profession "fpRifleman" "Assault Rifleman" "Atirador de Fuzil" "fp_profession_rifleman" "Kill with automatic rifles and machine guns to improve sustained fire." "Mate com fuzis automaticos e metralhadoras para melhorar fogo sustentado." "machinegunSkill" "combat" @{
		1 = "gunMGT0PipeMachineGun,ammo762mmBulletBall"
		2 = "gunMGT1AK47"
		3 = "ammo762mmBulletHP,modGunMuzzleBrake"
		4 = "gunMGT2TacticalAR,modGunBarrelExtender"
		5 = "ammo762mmBulletAP"
		6 = "gunMGT3M60,ammoBundle762mmBulletBall,ammoBundle762mmBulletHP,ammoBundle762mmBulletAP"
	} @("gunMGT0PipeMachineGun","gunMGT1AK47","gunMGT2TacticalAR","gunMGT3M60")),

	(Profession "fpSharpshooter" "Sharpshooter" "Atirador de Elite" "fp_profession_sharpshooter" "Kill with precision rifles to improve accuracy, scopes and rifle crafting." "Mate com rifles de precisao para melhorar mira, lunetas e fabricacao." "rifleSkill" "combat" @{
		1 = "gunRifleT0PipeRifle,ammo762mmBulletBall"
		2 = "gunRifleT1HuntingRifle,modGunScopeSmall"
		3 = "ammo762mmBulletHP,modGunScopeMedium,modGunBipod"
		4 = "gunRifleT2LeverActionRifle"
		5 = "ammo762mmBulletAP,modGunScopeLarge"
		6 = "gunRifleT3SniperRifle,ammoBundle762mmBulletBall,ammoBundle762mmBulletHP,ammoBundle762mmBulletAP"
	} @("gunRifleT0PipeRifle","gunRifleT1HuntingRifle","gunRifleT2LeverActionRifle","gunRifleT3SniperRifle")),

	(Profession "fpHunter" "Bow Hunter" "Cacador" "fp_profession_hunter" "Kill with bows to improve draw control, bows and arrow recipes." "Mate com arcos para melhorar controle, arcos e receitas de flechas." "bowSkill" "combat" @{
		1 = "gunBowT0PrimitiveBow,ammoArrowStone"
		2 = "gunBowT1WoodenBow,ammoArrowIron,modGunBowArrowRest"
		3 = "ammoArrowFlaming,modGunBowPolymerString"
		4 = "ammoArrowSteelAP,ammoBundleArrowIron"
		5 = "gunBowT3CompoundBow,ammoArrowExploding"
		6 = "ammoBundleArrowStone,ammoBundleArrowSteelAP,ammoBundleArrowFlaming,ammoBundleArrowExploding,modGunMeleeTheHunter"
	} @("gunBowT0PrimitiveBow","gunBowT1WoodenBow","gunBowT3CompoundBow")),

	(Profession "fpCrossbowman" "Crossbowman" "Besteiro" "fp_profession_crossbow" "Kill with crossbows to improve bolt damage and crossbow crafting." "Mate com bestas para melhorar dano dos virotes e fabricacao de bestas." "crossbow" "combat" @{
		1 = "ammoCrossbowBoltStone"
		2 = "gunBowT1IronCrossbow,ammoCrossbowBoltIron"
		3 = "ammoCrossbowBoltFlaming"
		4 = "ammoCrossbowBoltSteelAP,ammoBundleCrossbowBoltIron"
		5 = "gunBowT3CompoundCrossbow,ammoCrossbowBoltExploding"
		6 = "ammoBundleCrossbowBoltStone,ammoBundleCrossbowBoltSteelAP,ammoBundleCrossbowBoltFlaming,ammoBundleCrossbowBoltExploding"
	} @("gunBowT1IronCrossbow","gunBowT3CompoundCrossbow")),

	(Profession "fpShotgunner" "Shotgunner" "Cartucheiro" "fp_profession_shotgunner" "Kill with shotguns to improve close-range damage, shells and shotgun mods." "Mate com escopetas para melhorar dano de curta distancia, cartuchos e mods." "shotgunSkill" "combat" @{
		1 = "gunShotgunT0PipeShotgun,ammoShotgunShell"
		2 = "gunShotgunT1DoubleBarrel,modShotgunSawedOffBarrel,modGunChoke"
		3 = "ammoShotgunSlug,modGunDuckbill"
		4 = "gunShotgunT2PumpShotgun,modGunShotgunTubeExtenderMagazine"
		5 = "ammoShotgunBreachingSlug,modGunCrippleEm"
		6 = "gunShotgunT3AutoShotgun,ammoBundleShotgunShell,ammoBundleShotgunSlug,ammoBundleShotgunBreachingSlug"
	} @("gunShotgunT0PipeShotgun","gunShotgunT1DoubleBarrel","gunShotgunT2PumpShotgun","gunShotgunT3AutoShotgun")),

	(Profession "fpAssassin" "Knife Fighter" "Assassino" "fp_profession_assassin" "Kill with knives and machetes to improve blades, bleeding and stealth attacks." "Mate com facas e machetes para melhorar laminas, sangramento e ataques furtivos." "bladeSkill" "combat" @{
		1 = "meleeWpnBladeT0BoneKnife"
		2 = "meleeWpnBladeT1HuntingKnife,modMeleeSerratedBlade"
		3 = "modMeleeTemperedBlade"
		4 = ""
		5 = "meleeWpnBladeT3Machete"
		6 = ""
	} @("meleeWpnBladeT0BoneKnife","meleeWpnBladeT1HuntingKnife","meleeWpnBladeT3Machete")),

	(Profession "fpBrawler" "Brawler" "Pugilista" "fp_profession_brawler" "Kill with knuckles to improve fist weapons, stamina and stagger." "Mate com soqueiras para melhorar armas de punho, vigor e atordoamento." "knuckleSkill" "combat" @{
		1 = "meleeWpnKnucklesT0LeatherKnuckles"
		2 = "meleeWpnKnucklesT1IronKnuckles"
		3 = ""
		4 = ""
		5 = "meleeWpnKnucklesT3SteelKnuckles"
		6 = ""
	} @("meleeWpnKnucklesT0LeatherKnuckles","meleeWpnKnucklesT1IronKnuckles","meleeWpnKnucklesT3SteelKnuckles")),

	(Profession "fpCrusher" "Sledgehammer Fighter" "Esmagador" "fp_profession_crusher" "Kill with sledgehammers to improve heavy impact and knockdown." "Mate com marretas para melhorar impacto pesado e derrubadas." "sledgeSkill" "combat" @{
		1 = "meleeWpnSledgeT0StoneSledgehammer"
		2 = "meleeWpnSledgeT1IronSledgehammer,modMeleeWeightedHead"
		3 = ""
		4 = ""
		5 = "meleeWpnSledgeT3SteelSledgehammer"
		6 = ""
	} @("meleeWpnSledgeT0StoneSledgehammer","meleeWpnSledgeT1IronSledgehammer","meleeWpnSledgeT3SteelSledgehammer")),

	(Profession "fpClubs" "Club Fighter" "Pancada" "fp_profession_clubs" "Kill with clubs and bats to improve blunt damage and club modifications." "Mate com porretes e tacos para melhorar dano contundente e modificacoes." "clubSkill" "combat" @{
		1 = "meleeWpnClubT0WoodenClub"
		2 = "meleeWpnClubT1BaseballBat,modMeleeClubBarbedWire"
		3 = "modMeleeClubMetalSpikes"
		4 = "modMeleeClubMetalChain,modMeleeClubBurningShaft"
		5 = "meleeWpnClubT3SteelClub"
		6 = ""
	} @("meleeWpnClubT0WoodenClub","meleeWpnClubT1BaseballBat","meleeWpnClubT3SteelClub")),

	(Profession "fpSpearman" "Spearman" "Lanceiro" "fp_profession_spearman" "Kill with spears to improve reach, penetration and spear crafting." "Mate com lancas para melhorar alcance, penetracao e fabricacao." "spearSkill" "combat" @{
		1 = "meleeWpnSpearT0StoneSpear"
		2 = "meleeWpnSpearT1IronSpear"
		3 = ""
		4 = ""
		5 = "meleeWpnSpearT3SteelSpear"
		6 = ""
	} @("meleeWpnSpearT0StoneSpear","meleeWpnSpearT1IronSpear","meleeWpnSpearT3SteelSpear")),

	(Profession "fpBaton" "Baton Fighter" "Maniaco" "fp_profession_baton" "Kill with batons to improve electrical control and robotic melee technology." "Mate com cassetetes para melhorar controle eletrico e tecnologia robotica corpo a corpo." "batonJunkie" "combat" @{
		1 = "meleeWpnBatonT0PipeBaton"
		2 = ""
		3 = "meleeWpnBatonT2StunBaton"
		4 = "modMeleeStunBatonRepulsor"
		5 = ""
		6 = ""
	} @("meleeWpnBatonT0PipeBaton","meleeWpnBatonT2StunBaton")),

	(Profession "fpLooter" "Scavenger" "Saqueador" "fp_profession_looter" "Loot containers to improve search speed and the quality of discovered supplies." "Saqueie recipientes para melhorar velocidade de busca e qualidade dos suprimentos." "" "looter" @{
		1 = ""
		2 = "modArmorStoragePocket"
		3 = "modArmorDoubleStoragePocket"
		4 = "modArmorTreasureHunter"
		5 = "modArmorTripleStoragePocket"
		6 = "modArmorQuadStoragePocket"
	} @()),

	(Profession "fpLightArmor" "Light Armor" "Armeiro Leve" "fp_profession_light_armor" "Take damage in light armor to improve its protection and crafting quality." "Sofra dano com armadura leve para melhorar protecao e qualidade de fabricacao." "lightArmor" "armor" @{
		1 = "armorPrimitiveMaster,armorPrimitiveHelmet,armorPrimitiveOutfit,armorPrimitiveGloves,armorPrimitiveBoots"
		2 = "armorLightMaster,armorLumberjackHelmet,armorLumberjackOutfit,armorLumberjackGloves,armorLumberjackBoots,armorPreacherHelmet,armorPreacherOutfit,armorPreacherGloves,armorPreacherBoots"
		3 = "armorRogueHelmet,armorRogueOutfit,armorRogueGloves,armorRogueBoots,armorAthleticHelmet,armorAthleticOutfit,armorAthleticGloves,armorAthleticBoots"
		4 = "armorEnforcerHelmet,armorEnforcerOutfit,armorEnforcerGloves,armorEnforcerBoots,modArmorPlatingBasic"
		5 = ""
		6 = ""
	} @("armorPrimitiveMaster""armorLightMaster""armorLumberjackHelmet""armorLumberjackOutfit""armorLumberjackGloves""armorLumberjackBoots""armorPreacherHelmet""armorPreacherOutfit""armorPreacherGloves""armorPreacherBoots""armorRogueHelmet""armorRogueOutfit""armorRogueGloves""armorRogueBoots""armorAthleticHelmet""armorAthleticOutfit""armorAthleticGloves""armorAthleticBoots""armorEnforcerHelmet""armorEnforcerOutfit""armorEnforcerGloves""armorEnforcerBoots""""""""""""""""""""""""""""""""""""""""""")),

	(Profession "fpMediumArmor" "Medium Armor" "Armeiro Medio" "fp_profession_medium_armor" "Take damage in medium armor to improve balanced protection and crafting." "Sofra dano com armadura media para melhorar protecao equilibrada e fabricacao." "mediumArmor" "armor" @{
		1 = ""
		2 = "armorMediumMaster,armorFarmerHelmet,armorFarmerOutfit,armorFarmerGloves,armorFarmerBoots,armorBikerHelmet,armorBikerOutfit,armorBikerGloves,armorBikerBoots"
		3 = "armorScavengerHelmet,armorScavengerOutfit,armorScavengerGloves,armorScavengerBoots,armorRangerHelmet,armorRangerOutfit,armorRangerGloves,armorRangerBoots"
		4 = "armorCommandoHelmet,armorCommandoOutfit,armorCommandoGloves,armorCommandoBoots,armorAssassinHelmet,armorAssassinOutfit,armorAssassinGloves,armorAssassinBoots,modArmorImprovedFittings"
		5 = ""
		6 = "modArmorCustomizedFittings"
	} @("armorMediumMaster""armorFarmerHelmet""armorFarmerOutfit""armorFarmerGloves""armorFarmerBoots""armorBikerHelmet""armorBikerOutfit""armorBikerGloves""armorBikerBoots""armorScavengerHelmet""armorScavengerOutfit""armorScavengerGloves""armorScavengerBoots""armorRangerHelmet""armorRangerOutfit""armorRangerGloves""armorRangerBoots""armorCommandoHelmet""armorCommandoOutfit""armorCommandoGloves""armorCommandoBoots""armorAssassinHelmet""armorAssassinOutfit""armorAssassinGloves""armorAssassinBoots""""""""""""""""""""""""""""""""")),

	(Profession "fpHeavyArmor" "Heavy Armor" "Armeiro Pesado" "fp_profession_heavy_armor" "Take damage in heavy armor to improve maximum protection and crafting." "Sofra dano com armadura pesada para melhorar protecao maxima e fabricacao." "heavyArmor" "armor" @{
		1 = ""
		2 = "armorHeavyMaster,armorMinerHelmet,armorMinerOutfit,armorMinerGloves,armorMinerBoots"
		3 = "armorNomadHelmet,armorNomadOutfit,armorNomadGloves,armorNomadBoots"
		4 = "armorNerdHelmet,armorNerdOutfit,armorNerdGloves,armorNerdBoots,modArmorPlatingReinforced"
		5 = "armorRaiderHelmet,armorRaiderOutfit,armorRaiderGloves,armorRaiderBoots"
		6 = ""
	} @("armorHeavyMaster""armorMinerHelmet""armorMinerOutfit""armorMinerGloves""armorMinerBoots""armorNomadHelmet""armorNomadOutfit""armorNomadGloves""armorNomadBoots""armorNerdHelmet""armorNerdOutfit""armorNerdGloves""armorNerdBoots""armorRaiderHelmet""armorRaiderOutfit""armorRaiderGloves""armorRaiderBoots""""""""")),

	(Profession "fpCook" "Cook" "Cozinheiro" "fp_profession_cook" "Prepare food and drinks to unlock safer and more efficient recipes." "Prepare alimentos e bebidas para liberar receitas mais seguras e eficientes." "" "cook" @{
		1 = "foodCharredMeat,foodEggBoiled,drinkJarBoiledWater"
		2 = "foodCornOnTheCob,foodBakedPotato,foodCornBread,foodGrilledMeat,drinkJarGoldenRodTea,drinkJarHoneyTea"
		3 = "foodBoiledMeat,foodBaconAndEggs,drinkJarRedTea,drinkJarYuccaJuice,drinkJarCoffee,drinkJarBlackStrapCoffee"
		4 = "foodPumpkinBread,foodBlueberryPie,foodPumpkinPie,foodPumpkinCheesecake,foodVegetableStew,foodMeatStew,foodSteakAndPotato,drinkJarPureMineralWater"
		5 = "drinkYuccaJuiceSmoothie,drinkJarBeer,foodHoboStew,foodFishTacos,foodChiliDog,foodShamChowder,foodHoneyGlazedSham,foodCanSham"
		6 = "foodTunaFishGravyToast,foodShepardsPie,foodSpaghetti,foodGumboStew,foodHoneyBrisket,drinkJarGrandpasAwesomeSauce,drinkJarGrandpasMoonshine,drinkJarGrandpasLearningElixir"
	} @()),

	(Profession "fpFarmer" "Farmer" "Agricultor" "fp_profession_farmer" "Plant and harvest crops to improve yield and seed access." "Plante e colha cultivos para melhorar rendimento e acesso a sementes." "" "farmer" @{
		1 = "plantedCotton1,plantedGoldenrod1,plantedChrysanthemum1"
		2 = "plantedCoffee1,plantedYucca1,plantedAloe1,resourceCloth"
		3 = "plantedBlueberry1,plantedHop1"
		4 = "plantedPumpkin1,plantedMushroom1"
		5 = "plantedCorn1"
		6 = "plantedPotato1,plantedGraceCorn1,cntApiary"
	} @()),

	(Profession "fpLocksmith" "Locksmith" "Ladrao" "fp_profession_locksmith" "Practice lockpicking to improve lockpick reliability and production." "Pratique arrombamento para melhorar confiabilidade e producao de gazuas." "" "locksmith" @{
		1 = ""
		2 = "resourceLockPick"
		3 = "resourceLockPickBundle"
		4 = ""
		5 = ""
		6 = ""
	} @()),

	(Profession "fpDemolition" "Demolition Expert" "Especialista em Demolicao" "fp_profession_demolition" "Use explosives to unlock mines, grenades, rockets and demolition equipment." "Use explosivos para liberar minas, granadas, foguetes e equipamentos de demolicao." "explosivesSkill" "demolition" @{
		1 = "thrownAmmoMolotovCocktail,thrownAmmoPipeBomb"
		2 = "thrownGrenade,mineCandyTin"
		3 = "thrownDynamite,mineCookingPot,mineHubcap"
		4 = "thrownGrenadeContact,mineAirFilter,resourceGunPowderBundle"
		5 = "thrownTimedCharge,resourceRocketTip,resourceRocketCasing,ammoRocketFrag,ammoRocketHE"
		6 = "gunExplosivesT3RocketLauncher"
	} @("gunExplosivesT3RocketLauncher")),

	(Profession "fpEngineer" "Engineer" "Engenheiro" "fp_profession_engineer" "Craft workstations, electricity, traps, robotics and universal equipment mods." "Fabrique estacoes, eletricidade, armadilhas, robotica e mods universais." "roboticsSkill" "engineer" @{
		1 = "forge,meleeToolWireTool"
		2 = "workbench,toolBellows,gunBotT1JunkSledge,modGunFlashlight,modArmorHelmetLight,modGunReflexSight"
		3 = "toolAnvil,cementMixer,generatorbank,electricwirerelay,switch,tripwirepost,ceilingLight01_player,ceilingLight07_player,industrialLight01_player,industrialLight02_player,gunBotT2JunkTurret,ammoJunkTurretRegular"
		4 = "chemistryStation,batterybank,motionsensor,electrictimerrelay,pressureplate,pressureplateLong,spotlightPlayer,speaker,electricfencepost,dartTrap,bladeTrap,ammoDartIron,ammoJunkTurretShell,modMeleeStructuralBrace"
		5 = "shotgunTurret,autoTurret,gunBotT3JunkDrone,ammoJunkTurretAP,modRoboticDroneArmorPlatingMod,modRoboticDroneCargoMod,modRoboticDroneHeadlampMod"
		6 = "toolForgeCrucible,modRoboticDroneMoraleBoosterMod,ammoBundleJunkTurretRegular,ammoBundleJunkTurretShell,ammoBundleJunkTurretAP"
	} @("gunBotT1JunkSledge","gunBotT2JunkTurret","gunBotT3JunkDrone")),

	(Profession "fpMechanic" "Mechanic" "Mecanico" "fp_profession_mechanic" "Salvage machinery and craft vehicles, powered tools and vehicle modifications." "Desmonte maquinas e fabrique veiculos, ferramentas motorizadas e mods." "salvageTool" "mechanic" @{
		1 = "meleeToolSalvageT1Wrench,vehicleWheels,vehicleBicycleChassis,vehicleBicycleHandlebars,vehicleBicyclePlaceable"
		2 = "meleeToolSalvageT2Ratchet,vehicleMinibikeChassis,vehicleMinibikeHandlebars,vehicleMinibikePlaceable,resourceOil,ammoGasCan,modVehicleFuelSaver"
		3 = "meleeToolSalvageT3ImpactDriver,vehicleMotorcycleChassis,vehicleMotorcycleHandlebars,vehicleMotorcyclePlaceable,ammoGasCanBundle,modVehicleOffRoadHeadlights,modVehicleReserveFuelTank,modMeleeErgonomicGrip"
		4 = "vehicleTruck4x4Chassis,vehicleTruck4x4Accessories,vehicleTruck4x4Placeable,modVehicleExpandedSeat,modVehicleStorage"
		5 = "vehicleGyroCopterChassis,vehicleGyroCopterAccessories,vehicleGyrocopterPlaceable,modVehicleSuperCharger,modVehicleArmor"
		6 = "modVehiclePlow,carBattery"
	} @("meleeToolSalvageT1Wrench","meleeToolSalvageT2Ratchet","meleeToolSalvageT3ImpactDriver","carBattery")),

	(Profession "fpMedic" "Medic" "Medico" "fp_profession_medic" "Craft medicine and use treatment supplies to improve medical capability." "Fabrique medicamentos e use tratamentos para melhorar capacidade medica." "medical" "medic" @{
		1 = "medicalAloeCream,medicalBandage,medicalSplint"
		2 = "medicalFirstAidBandage,drugVitamins,drugPainkillers"
		3 = "medicalPlasterCast,drugHerbalAntibiotics"
		4 = "medicalFirstAidKit,drugRecog"
		5 = "drugAntibiotics,drugSteroids,drugFortBites"
		6 = "modRoboticDroneMedicMod"
	} @()),

	(Profession "fpBuilder" "Builder" "Construtor" "fp_profession_builder" "Build, repair and upgrade structures to improve construction tools and materials." "Construa, repare e melhore estruturas para aprimorar ferramentas e materiais." "repairTool" "builder" @{
		1 = "frameShapes,woodShapes"
		2 = "meleeToolRepairT1ClawHammer,cobblestoneShapes,ironDoorBlockVariantHelper,ironHatchBlockVariantHelper,ladderMetal"
		3 = "meleeToolRepairT3Nailgun,concreteShapes,ironGarageDoorBlockVariantHelper,metalReinforcedWoodDrawBridge"
		4 = "steelShapes,vaultDoor01,vaultHatch01,ironGarageDoor_PoweredBlockVariantHelper"
		5 = "woodenGarageDoor3x3_PoweredBlockVariantHelper,woodenGarageDoor4x3_PoweredBlockVariantHelper,woodenGarageDoor5x3_PoweredBlockVariantHelper,steelGarageDoor3x3_PoweredBlockVariantHelper,steelGarageDoor4x3_PoweredBlockVariantHelper,steelGarageDoor5x3_PoweredBlockVariantHelper"
		6 = "vaultDoor01_Powered,vaultDoor01Double_Powered,vaultHatch01_Powered,metalReinforcedWoodDrawBridgePowered"
	} @("meleeToolRepairT1ClawHammer","meleeToolRepairT3Nailgun")),

	(Profession "fpSurvivor" "Survivor" "Sobrevivente" "fp_profession_survivor" "Stay alive and endure hostile damage to improve general survival efficiency." "Permanece vivo e suporte dano hostil para melhorar eficiencia geral de sobrevivencia." "" "survivor" @{
		1 = "bedroll,cntWoodWritableCrate"
		2 = "campfire,cntDewCollector,toolDewGatherer"
		3 = "toolDewTarp,toolDewFilter,modArmorImpactBracing"
		4 = "modArmorWaterPurifier,modRadiationReady,modMeleeFortifyingGrip,biomeWeatherItem1,biomeWeatherItem2"
		5 = "toolApiaryBroodBox,toolApiarySmoker,biomeWeatherItem3"
		6 = "toolApiaryExtractor,biomeWeatherItem4"
	} @()),

	(Profession "fpInfiltrator" "Infiltrator" "Infiltrador" "fp_profession_infiltrator" "Perform stealth kills to improve silence, movement and covert equipment." "Realize abates furtivos para melhorar silencio, movimento e equipamentos discretos." "" "infiltrator" @{
		1 = ""
		2 = "modArmorMuffledConnectors,modGunSoundSuppressorSilencer"
		3 = "modArmorStealthBoots"
		4 = "modArmorAdvancedMuffledConnectors"
		5 = ""
		6 = ""
	} @()),

	(Profession "fpMerchant" "Merchant" "Mercador" "fp_profession_merchant" "Buy and sell with traders to improve prices and commercial equipment." "Compre e venda com mercadores para melhorar precos e equipamentos comerciais." "" "merchant" @{
		1 = ""
		2 = "modArmorCigar"
		3 = ""
		4 = ""
		5 = ""
		6 = ""
	} @())
)

# Keep armor quality groups explicit. Adjacent quoted literals are not
# concatenated by PowerShell and previously produced malformed XML tags.
($professions | Where-Object Id -eq "fpLightArmor").QualityItems = @(
	"armorPrimitiveMaster",
	"armorLightMaster",
	"armorLumberjackHelmet", "armorLumberjackOutfit", "armorLumberjackGloves", "armorLumberjackBoots",
	"armorPreacherHelmet", "armorPreacherOutfit", "armorPreacherGloves", "armorPreacherBoots",
	"armorRogueHelmet", "armorRogueOutfit", "armorRogueGloves", "armorRogueBoots",
	"armorAthleticHelmet", "armorAthleticOutfit", "armorAthleticGloves", "armorAthleticBoots",
	"armorEnforcerHelmet", "armorEnforcerOutfit", "armorEnforcerGloves", "armorEnforcerBoots"
)

($professions | Where-Object Id -eq "fpMediumArmor").QualityItems = @(
	"armorMediumMaster",
	"armorFarmerHelmet", "armorFarmerOutfit", "armorFarmerGloves", "armorFarmerBoots",
	"armorBikerHelmet", "armorBikerOutfit", "armorBikerGloves", "armorBikerBoots",
	"armorScavengerHelmet", "armorScavengerOutfit", "armorScavengerGloves", "armorScavengerBoots",
	"armorRangerHelmet", "armorRangerOutfit", "armorRangerGloves", "armorRangerBoots",
	"armorCommandoHelmet", "armorCommandoOutfit", "armorCommandoGloves", "armorCommandoBoots",
	"armorAssassinHelmet", "armorAssassinOutfit", "armorAssassinGloves", "armorAssassinBoots"
)

($professions | Where-Object Id -eq "fpHeavyArmor").QualityItems = @(
	"armorHeavyMaster",
	"armorMinerHelmet", "armorMinerOutfit", "armorMinerGloves", "armorMinerBoots",
	"armorNomadHelmet", "armorNomadOutfit", "armorNomadGloves", "armorNomadBoots",
	"armorNerdHelmet", "armorNerdOutfit", "armorNerdGloves", "armorNerdBoots",
	"armorRaiderHelmet", "armorRaiderOutfit", "armorRaiderGloves", "armorRaiderBoots"
)

function EscapeXml([string]$value) {
	if ($null -eq $value) { return "" }
	return [System.Security.SecurityElement]::Escape($value)
}

function EscapeXPathLiteral([string]$value) {
	if ($null -eq $value) { return "''" }
	if (-not $value.Contains("'")) { return "'$value'" }
	if (-not $value.Contains('"')) { return '"' + $value + '"' }

	$segments = $value -split "'"
	$quotedSegments = @()
	foreach ($segment in $segments) {
		$quotedSegments += "'$segment'"
	}
	return "concat($($quotedSegments -join ', ""''"", '))"
}

function GetDisplayItem([string]$token) {
	if ([string]::IsNullOrWhiteSpace($token)) { return "" }
	$clean = $token.Trim()
	return $clean
}

function BonusText {
	param([pscustomobject]$Profession, [int]$Level)

	if ($Level -le 1) {
		return [pscustomobject]@{
			English = "Level 1: no passive bonus yet"
			Portuguese = "Nivel 1: sem bonus passivo ainda"
		}
	}

	$i = $Level - 2
	switch ($Profession.BonusEffect) {
		"combat" {
			$degrade = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: durability loss -${degrade}%"
				Portuguese = "Nivel ${Level}: perda de durabilidade -${degrade}%"
			}
		}
		"smg" {
			$degrade = @(8,16,24,32,40)[$i]
			$reload = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: SMG durability loss -${degrade}%, reload speed +${reload}%"
				Portuguese = "Nivel ${Level}: perda de durabilidade da SMG -${degrade}%, recarga +${reload}%"
			}
		}
		"demolition" {
			$speed = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: explosive crafting speed +${speed}%"
				Portuguese = "Nivel ${Level}: fabricacao de explosivos +${speed}%"
			}
		}
		"harvest" {
			$block = @(10,20,30,40,50)[$i]
			$harvest = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: block damage +${block}%, harvest yield +${harvest}%"
				Portuguese = "Nivel ${Level}: dano a blocos +${block}%, coleta +${harvest}%"
			}
		}
		"looter" {
			$speed = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: better scavenged supplies, search speed +${speed}%"
				Portuguese = "Nivel ${Level}: suprimentos saqueados melhores, busca +${speed}%"
			}
		}
		"armor" {
			$resist = @(1,2,3,4,5)[$i]
			$degrade = @(4,8,12,16,20)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: armor resistance +${resist}, durability loss -${degrade}%"
				Portuguese = "Nivel ${Level}: resistencia da armadura +${resist}, perda de durabilidade -${degrade}%"
			}
		}
		"cook" {
			$speed = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: food and drink crafting speed +${speed}%"
				Portuguese = "Nivel ${Level}: fabricacao de comida e bebida +${speed}%"
			}
		}
		"farmer" {
			$yield = @(10,20,35,50,75)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: crop yield +${yield}%"
				Portuguese = "Nivel ${Level}: rendimento das colheitas +${yield}%"
			}
		}
		"locksmith" {
			$time = @(8,16,24,32,40)[$i]
			$break = @(10,20,30,40,50)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: lockpick time -${time}%, break chance -${break}%"
				Portuguese = "Nivel ${Level}: tempo de arrombamento -${time}%, quebra -${break}%"
			}
		}
		"engineer" {
			$speed = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: stations, electric and robotic crafting speed +${speed}%"
				Portuguese = "Nivel ${Level}: fabricacao de estacoes, eletrica e robotica +${speed}%"
			}
		}
		"mechanic" {
			$block = @(10,20,30,40,50)[$i]
			$harvest = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: salvage damage +${block}%, salvage yield +${harvest}%"
				Portuguese = "Nivel ${Level}: dano de desmonte +${block}%, rendimento +${harvest}%"
			}
		}
		"medic" {
			$heal = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: healing power +${heal}%"
				Portuguese = "Nivel ${Level}: poder de cura +${heal}%"
			}
		}
		"builder" {
			$repair = @(10,20,30,40,50)[$i]
			$time = @(5,10,15,20,25)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: repair amount +${repair}%, repair time -${time}%"
				Portuguese = "Nivel ${Level}: reparo +${repair}%, tempo de reparo -${time}%"
			}
		}
		"survivor" {
			$stat = @(5,10,15,30,40)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: maximum health and stamina +${stat}"
				Portuguese = "Nivel ${Level}: vida e vigor maximos +${stat}"
			}
		}
		"infiltrator" {
			$noise = @(5,10,15,20,25)[$i]
			$speed = @(3,6,9,12,15)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: noise -${noise}%, crouch speed +${speed}%"
				Portuguese = "Nivel ${Level}: ruido -${noise}%, velocidade agachado +${speed}%"
			}
		}
		"merchant" {
			$barter = @(2,4,6,8,10)[$i]
			return [pscustomobject]@{
				English = "Level ${Level}: buying and selling prices +${barter}%"
				Portuguese = "Nivel ${Level}: precos de compra e venda +${barter}%"
			}
		}
		default {
			return [pscustomobject]@{
				English = "Level ${Level}: profession bonuses improved"
				Portuguese = "Nivel ${Level}: bonus do oficio melhorados"
			}
		}
	}
}

function XpInstruction {
	param([pscustomobject]$Profession)

	switch ($Profession.Id) {
		"fpMiner" { return [pscustomobject]@{ English = "Gain XP by breaking stone, ore, boulders, soil, clay, sand and snow; mining tools improve gains."; Portuguese = "Ganhe XP quebrando pedra, minerios, pedregulhos, solo, argila, areia e neve; ferramentas de mineracao melhoram os ganhos." } }
		"fpLumberjack" { return [pscustomobject]@{ English = "Gain XP by cutting trees and stumps; axes and chainsaws improve gains."; Portuguese = "Ganhe XP cortando arvores e tocos; machados e serras eletricas melhoram os ganhos." } }
		"fpLooter" { return [pscustomobject]@{ English = "Gain XP by taking original items from loot containers for the first time."; Portuguese = "Ganhe XP retirando itens originais de recipientes de saque pela primeira vez." } }
		"fpLightArmor" { return [pscustomobject]@{ English = "Gain XP by taking damage while wearing light armor pieces; more matching pieces give more XP."; Portuguese = "Ganhe XP sofrendo dano usando pecas de armadura leve; mais pecas do mesmo tipo dao mais XP." } }
		"fpMediumArmor" { return [pscustomobject]@{ English = "Gain XP by taking damage while wearing medium armor pieces; more matching pieces give more XP."; Portuguese = "Ganhe XP sofrendo dano usando pecas de armadura media; mais pecas do mesmo tipo dao mais XP." } }
		"fpHeavyArmor" { return [pscustomobject]@{ English = "Gain XP by taking damage while wearing heavy armor pieces; more matching pieces give more XP."; Portuguese = "Ganhe XP sofrendo dano usando pecas de armadura pesada; mais pecas do mesmo tipo dao mais XP." } }
		"fpCook" { return [pscustomobject]@{ English = "Gain XP by crafting food and drinks."; Portuguese = "Ganhe XP fabricando comidas e bebidas." } }
		"fpFarmer" { return [pscustomobject]@{ English = "Gain XP by harvesting plants, crops, fibers and seeds, and by planting crops."; Portuguese = "Ganhe XP colhendo plantas, plantacoes, fibras e sementes, e plantando cultivos." } }
		"fpLocksmith" { return [pscustomobject]@{ English = "Gain XP by attempting lockpicking."; Portuguese = "Ganhe XP tentando arrombar fechaduras." } }
		"fpDemolition" { return [pscustomobject]@{ English = "Gain XP by killing with explosives."; Portuguese = "Ganhe XP matando com explosivos." } }
		"fpEngineer" { return [pscustomobject]@{ English = "Gain XP by completing any craft except food and drinks, whether in your inventory or at a workstation."; Portuguese = "Ganhe XP concluindo qualquer fabricacao exceto comidas e bebidas, seja no inventario ou em uma bancada." } }
		"fpMechanic" { return [pscustomobject]@{ English = "Gain XP by salvaging machinery."; Portuguese = "Ganhe XP desmontando maquinas." } }
		"fpMedic" { return [pscustomobject]@{ English = "Gain XP by using medical supplies and restoring health."; Portuguese = "Ganhe XP usando suprimentos medicos e recuperando vida." } }
		"fpBuilder" { return [pscustomobject]@{ English = "Gain XP by placing, repairing and upgrading blocks."; Portuguese = "Ganhe XP colocando, reparando e melhorando blocos." } }
		"fpSurvivor" { return [pscustomobject]@{ English = "Gain XP by surviving over time, taking hostile damage and completing starter survival objectives."; Portuguese = "Ganhe XP sobrevivendo com o tempo, sofrendo dano hostil e concluindo objetivos iniciais de sobrevivencia." } }
		"fpInfiltrator" { return [pscustomobject]@{ English = "Gain XP by performing stealth kills."; Portuguese = "Ganhe XP fazendo abates furtivos." } }
		"fpMerchant" { return [pscustomobject]@{ English = "Gain XP by buying and selling with traders."; Portuguese = "Ganhe XP comprando e vendendo com mercadores." } }
		default {
			if ($Profession.BonusEffect -eq "combat" -or $Profession.BonusEffect -eq "smg") {
				return [pscustomobject]@{ English = "Gain XP by killing zombies or animals with this profession's weapon type."; Portuguese = "Ganhe XP matando zumbis ou animais com o tipo de arma deste oficio." }
			}
			return [pscustomobject]@{ English = "Gain XP through practical use of this profession."; Portuguese = "Ganhe XP usando este oficio na pratica." }
		}
	}
}

$progression = [System.Text.StringBuilder]::new()
[void]$progression.AppendLine('<?xml version="1.0" encoding="UTF-8"?>')
[void]$progression.AppendLine('<configs>')
[void]$progression.AppendLine('	<!-- Only the independent profession tree remains visible and functional. -->')
[void]$progression.AppendLine('	<set xpath="/progression/level/@skill_points_per_level">0</set>')
[void]$progression.AppendLine('	<setattribute xpath="/progression/attributes/attribute[not(@name=''attCrafting'')]" name="hidden">true</setattribute>')
[void]$progression.AppendLine('	<setattribute xpath="/progression/attributes/attribute[@name=''attCrafting'']" name="name_key">fpProfessionsCategory</setattribute>')
[void]$progression.AppendLine('	<setattribute xpath="/progression/attributes/attribute[@name=''attCrafting'']" name="desc_key">fpProfessionsCategoryDesc</setattribute>')
[void]$progression.AppendLine('	<setattribute xpath="/progression/skills/skill" name="hidden">true</setattribute>')
[void]$progression.AppendLine('	<setattribute xpath="/progression/skills/book_group" name="hidden">true</setattribute>')
[void]$progression.AppendLine('	<setattribute xpath="/progression/perks/perk" name="hidden">true</setattribute>')
[void]$progression.AppendLine('	<setattribute xpath="/progression/crafting_skills/crafting_skill" name="hidden">true</setattribute>')
[void]$progression.AppendLine('	<setattribute xpath="/progression/perks/book" name="hidden">true</setattribute>')
[void]$progression.AppendLine('	<remove xpath="/progression/attributes/attribute[not(@name=''attCrafting'')]/effect_group/*" />')
[void]$progression.AppendLine('	<remove xpath="/progression/perks/perk/effect_group/*" />')
[void]$progression.AppendLine('	<remove xpath="/progression/perks/book/effect_group/*" />')
[void]$progression.AppendLine('	<append xpath="/progression/crafting_skills">')

foreach ($profession in $professions) {
	$id = $profession.Id
	[void]$progression.AppendLine("		<crafting_skill name=`"$id`" max_level=`"6`" parent=`"attCrafting`" name_key=`"${id}Name`" desc_key=`"${id}Desc`" long_desc_key=`"${id}LongDesc`" icon=`"$($profession.Icon)`">")

	$displayedItems = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
	for ($level = 1; $level -le 6; $level++) {
		$bonusItem = "fpBonus_${id}_${level}"
		[void]$progression.AppendLine("			<display_entry item=`"$bonusItem`" has_quality=`"false`" unlock_level=`"$level`" />")

		$items = [string]$profession.Unlocks[$level]
		if (-not [string]::IsNullOrWhiteSpace($items)) {
			foreach ($rawItem in ($items -split ',')) {
				$item = $rawItem.Trim()
				if ([string]::IsNullOrWhiteSpace($item)) { continue }
				$displayItem = GetDisplayItem $item
				if (-not $displayedItems.Add($displayItem)) { continue }
				[void]$progression.AppendLine("			<display_entry item=`"$displayItem`" has_quality=`"false`" unlock_level=`"$level`" />")
			}
		}
	}

	[void]$progression.AppendLine('			<effect_group>')
	for ($level = 1; $level -le 6; $level++) {
		$items = [string]$profession.Unlocks[$level]
		if (-not [string]::IsNullOrWhiteSpace($items)) {
			$levelRange = if ($level -eq 6) { "6" } else { "$level,6" }
			[void]$progression.AppendLine("				<passive_effect name=`"RecipeTagUnlocked`" operation=`"base_set`" level=`"$levelRange`" value=`"1`" tags=`"$items`" />")
		}
	}

	if ($profession.QualityItems.Count -gt 0) {
		$qualityTags = $profession.QualityItems -join ','
		[void]$progression.AppendLine("				<passive_effect name=`"CraftingTier`" operation=`"base_add`" level=`"2,3,4,5,6`" value=`"1,2,3,4,5`" tags=`"$qualityTags`" />")
	}

	switch ($profession.BonusEffect) {
		"combat" {
			[void]$progression.AppendLine("				<passive_effect name=`"DegradationPerUse`" operation=`"perc_add`" level=`"2,3,4,5,6`" value=`"-.05,-.10,-.15,-.20,-.25`" tags=`"$($profession.BonusTags)`" />")
		}
		"smg" {
			[void]$progression.AppendLine('				<passive_effect name="DegradationPerUse" operation="perc_add" level="2,3,4,5,6" value="-.08,-.16,-.24,-.32,-.40" tags="9mmGun" />')
			[void]$progression.AppendLine('				<passive_effect name="ReloadSpeedMultiplier" operation="perc_add" level="2,3,4,5,6" value=".05,.10,.15,.20,.25" tags="9mmGun" />')
		}
		"demolition" {
			[void]$progression.AppendLine('				<passive_effect name="CraftingTime" operation="perc_add" level="2,3,4,5,6" value="-.05,-.10,-.15,-.20,-.25" tags="explosivesSkill" />')
		}
		"harvest" {
			[void]$progression.AppendLine("				<passive_effect name=`"BlockDamage`" operation=`"perc_add`" level=`"2,3,4,5,6`" value=`".10,.20,.30,.40,.50`" tags=`"$($profession.BonusTags)`" />")
			[void]$progression.AppendLine("				<passive_effect name=`"HarvestCount`" operation=`"perc_add`" level=`"2,3,4,5,6`" value=`".05,.10,.15,.20,.25`" tags=`"$($profession.BonusTags)`" />")
		}
		"looter" {
			[void]$progression.AppendLine('				<passive_effect name="LootStage" operation="base_add" level="2,3,4,5,6" value="3,6,10,15,21" />')
			[void]$progression.AppendLine('				<passive_effect name="ScavengingTime" operation="perc_add" level="2,3,4,5,6" value="-.05,-.10,-.15,-.20,-.25" />')
		}
		"armor" {
			[void]$progression.AppendLine("				<passive_effect name=`"PhysicalDamageResist`" operation=`"base_add`" level=`"2,3,4,5,6`" value=`"1,2,3,4,5`" tags=`"$($profession.BonusTags)`" />")
			[void]$progression.AppendLine("				<passive_effect name=`"DegradationPerUse`" operation=`"perc_add`" level=`"2,3,4,5,6`" value=`"-.04,-.08,-.12,-.16,-.20`" tags=`"$($profession.BonusTags)`" />")
		}
		"cook" {
			[void]$progression.AppendLine('				<passive_effect name="CraftingTime" operation="perc_add" level="2,3,4,5,6" value="-.05,-.10,-.15,-.20,-.25" tags="food,cooking" />')
		}
		"farmer" {
			[void]$progression.AppendLine('				<passive_effect name="HarvestCount" operation="perc_add" level="2,3,4,5,6" value=".10,.20,.35,.50,.75" tags="cropHarvest" />')
		}
		"locksmith" {
			[void]$progression.AppendLine('				<passive_effect name="LockPickTime" operation="perc_add" level="2,3,4,5,6" value="-.08,-.16,-.24,-.32,-.40" />')
			[void]$progression.AppendLine('				<passive_effect name="LockPickBreakChance" operation="perc_add" level="2,3,4,5,6" value="-.10,-.20,-.30,-.40,-.50" />')
		}
		"engineer" {
			[void]$progression.AppendLine('				<passive_effect name="CraftingTime" operation="perc_add" level="2,3,4,5,6" value="-.05,-.10,-.15,-.20,-.25" tags="workbenchCrafting,electricianSkill,roboticsSkill" />')
		}
		"mechanic" {
			[void]$progression.AppendLine('				<passive_effect name="BlockDamage" operation="perc_add" level="2,3,4,5,6" value=".10,.20,.30,.40,.50" tags="salvageTool" />')
			[void]$progression.AppendLine('				<passive_effect name="HarvestCount" operation="perc_add" level="2,3,4,5,6" value=".05,.10,.15,.20,.25" tags="salvageTool" />')
		}
		"medic" {
			[void]$progression.AppendLine('				<passive_effect name="EntityHeal" operation="perc_add" level="2,3,4,5,6" value=".05,.10,.15,.20,.25" tags="medical" />')
		}
		"builder" {
			[void]$progression.AppendLine('				<passive_effect name="BlockRepairAmount" operation="perc_add" level="2,3,4,5,6" value=".10,.20,.30,.40,.50" tags="repairTool" />')
			[void]$progression.AppendLine('				<passive_effect name="RepairTime" operation="perc_add" level="2,3,4,5,6" value="-.05,-.10,-.15,-.20,-.25" />')
		}
		"survivor" {
			[void]$progression.AppendLine('				<passive_effect name="HealthMax" operation="base_add" level="2,3,4,5,6" value="5,10,15,30,40" />')
			[void]$progression.AppendLine('				<passive_effect name="StaminaMax" operation="base_add" level="2,3,4,5,6" value="5,10,15,30,40" />')
		}
		"infiltrator" {
			[void]$progression.AppendLine('				<passive_effect name="NoiseMultiplier" operation="perc_add" level="2,3,4,5,6" value="-.05,-.10,-.15,-.20,-.25" />')
			[void]$progression.AppendLine('				<passive_effect name="CrouchSpeed" operation="perc_add" level="2,3,4,5,6" value=".03,.06,.09,.12,.15" />')
		}
		"merchant" {
			[void]$progression.AppendLine('				<passive_effect name="BarteringBuying" operation="perc_add" level="2,3,4,5,6" value=".02,.04,.06,.08,.10" />')
			[void]$progression.AppendLine('				<passive_effect name="BarteringSelling" operation="perc_add" level="2,3,4,5,6" value=".02,.04,.06,.08,.10" />')
		}
	}

	for ($level = 1; $level -le 6; $level++) {
		[void]$progression.AppendLine("				<effect_description level=`"$level`" desc_key=`"${id}Rank${level}Desc`" long_desc_key=`"${id}Rank${level}LongDesc`" />")
	}

	[void]$progression.AppendLine('			</effect_group>')
	[void]$progression.AppendLine('		</crafting_skill>')
}

[void]$progression.AppendLine('	</append>')
[void]$progression.AppendLine('</configs>')
[System.IO.File]::WriteAllText((Join-Path $root "Config\progression.xml"), $progression.ToString(), [System.Text.UTF8Encoding]::new($false))

$uiProgressionPath = Join-Path $root "Staging\1_FP_ModernUI\Config\progression.xml"
$uiProgressionNoop = @"
<?xml version="1.0" encoding="UTF-8"?>
<configs>
	<!-- Profession progression is registered by FP_RealisticSurvival\Config\progression.xml.
	     The UI mod must not append the same crafting_skill nodes again, otherwise
	     progression loading fails with duplicate keys such as fpMiner. -->
</configs>
"@
[System.IO.File]::WriteAllText($uiProgressionPath, $uiProgressionNoop, [System.Text.UTF8Encoding]::new($false))

function LocalizationLine {
	param([string]$Key, [string]$File, [string]$Type, [string]$English, [string]$Portuguese)
	$englishEscaped = $English.Replace('"', '""')
	$portugueseEscaped = $Portuguese.Replace('"', '""')
	return "$Key,$File,$Type,,,`"$englishEscaped`",,,,,,,,,`"$portugueseEscaped`",,,,"
}

$localizationPath = Join-Path $root "Config\Localization.csv"
$existing = [System.IO.File]::ReadAllText($localizationPath)
$marker = "# FP_PROFESSIONS_GENERATED"
$markerIndex = $existing.IndexOf($marker, [System.StringComparison]::Ordinal)
if ($markerIndex -ge 0) {
	$existing = $existing.Substring(0, $markerIndex).TrimEnd()
}

$localization = [System.Text.StringBuilder]::new()
[void]$localization.AppendLine($existing)
[void]$localization.AppendLine($marker)
$professionsPortuguese = "Of$([char]0x00ED)cios"
$professionPortuguese = "Of$([char]0x00ED)cio"
[void]$localization.AppendLine((LocalizationLine "fpProfessionsCategory" "progression" "Attribute" "Professions" $professionsPortuguese))
[void]$localization.AppendLine((LocalizationLine "fpProfessionsCategoryDesc" "progression" "Attribute" "Every profession advances independently through practical use." "Cada oficio progride separadamente por meio do uso pratico."))
[void]$localization.AppendLine((LocalizationLine "attcrafting" "progression" "Attribute" "Professions" $professionsPortuguese))
[void]$localization.AppendLine((LocalizationLine "attCrafting" "progression" "Attribute" "Professions" $professionsPortuguese))
[void]$localization.AppendLine((LocalizationLine "xuiSkills" "UI" "XUI" "Professions" $professionsPortuguese))
[void]$localization.AppendLine((LocalizationLine "xuiWPskills" "" "Skills Window Paging in Game" "Professions" $professionsPortuguese))
[void]$localization.AppendLine((LocalizationLine "xuiCraftingSkillsName" "xui" "UI" "Profession" $professionPortuguese))
[void]$localization.AppendLine((LocalizationLine "xuiCraftingSkillsLevel" "xui" "UI" "Profession Level" "Nivel do $professionPortuguese"))
foreach ($profession in $professions) {
	$id = $profession.Id
	$xpText = XpInstruction $profession
	$descEn = "$($profession.EnglishDescription) XP: $($xpText.English)"
	$descPt = "$($profession.PortugueseDescription) XP: $($xpText.Portuguese)"
	[void]$localization.AppendLine((LocalizationLine "${id}Name" "progression" "Profession" $profession.English $profession.Portuguese))
	[void]$localization.AppendLine((LocalizationLine "${id}Desc" "progression" "Profession" $descEn $descPt))
	[void]$localization.AppendLine((LocalizationLine "${id}LongDesc" "progression" "Profession" "$descEn\nXP thresholds: 1,000 / 4,000 / 12,000 / 30,000 / 70,000." "$descPt\nLimites de XP: 1.000 / 4.000 / 12.000 / 30.000 / 70.000."))
	for ($level = 1; $level -le 6; $level++) {
		$items = [string]$profession.Unlocks[$level]
		$unlockTextEn = if ([string]::IsNullOrWhiteSpace($items)) { "No recipe unlock; improves profession bonuses." } else { "Unlocks the level $level recipe group." }
		$unlockTextPt = if ([string]::IsNullOrWhiteSpace($items)) { "Sem nova receita; melhora os bonus do oficio." } else { "Libera o grupo de receitas do nivel $level." }
		$bonus = BonusText $profession $level
		$bonusItem = "fpBonus_${id}_${level}"
		[void]$localization.AppendLine((LocalizationLine "${id}Bonus${level}Name" "progression" "Profession" $bonus.English $bonus.Portuguese))
		[void]$localization.AppendLine((LocalizationLine $bonusItem "items" "Item" $bonus.English $bonus.Portuguese))
		[void]$localization.AppendLine((LocalizationLine "${bonusItem}Desc" "items" "Item" "$($bonus.English). This marker only describes the profession bonus." "$($bonus.Portuguese). Este marcador apenas descreve o bonus do oficio."))
		[void]$localization.AppendLine((LocalizationLine "${id}Level${level}Unlocks" "progression" "Profession" "Level $level recipes" "Receitas do nivel $level"))
		[void]$localization.AppendLine((LocalizationLine "${id}Rank${level}Desc" "progression" "Profession" "Level $level" "Nivel $level"))
		[void]$localization.AppendLine((LocalizationLine "${id}Rank${level}LongDesc" "progression" "Profession" "$($bonus.English). $unlockTextEn" "$($bonus.Portuguese). $unlockTextPt"))
	}
}

[void]$localization.AppendLine((LocalizationLine "modArmorCigarDesc" "item_modifiers" "mod" "Look intimidating and receive 10% better buying and selling prices." "Tenha uma aparencia intimidadora e receba precos 10% melhores ao comprar e vender."))
[void]$localization.AppendLine((LocalizationLine "modArmorPerceptionDesc" "item_modifiers" "mod" "Improves ranged weapon handling and loot awareness." "Melhora o controle de armas a distancia e a percepcao de espolios."))
[void]$localization.AppendLine((LocalizationLine "modArmorStrengthDesc" "item_modifiers" "mod" "Improves melee and tool block damage." "Melhora o dano contra blocos com armas corpo a corpo e ferramentas."))
[void]$localization.AppendLine((LocalizationLine "modArmorFortitudeDesc" "item_modifiers" "mod" "Improves maximum health and physical resistance." "Melhora a vida maxima e a resistencia fisica."))
[void]$localization.AppendLine((LocalizationLine "modArmorAgilityDesc" "item_modifiers" "mod" "Improves movement and reduces noise." "Melhora o movimento e reduz o ruido."))
[void]$localization.AppendLine((LocalizationLine "modArmorIntellectDesc" "item_modifiers" "mod" "Improves crafting speed and trader prices." "Melhora a velocidade de fabricacao e os precos dos mercadores."))
[void]$localization.AppendLine((LocalizationLine "modArmorTreasureHunterDesc" "item_modifiers" "mod" "Improves loot quality, loot quantity and search speed." "Melhora a qualidade e quantidade encontrada, alem da velocidade de busca."))
[void]$localization.AppendLine((LocalizationLine "modRadiationReadyDesc" "item_modifiers" "Mod" "Repurposed filtration protects against infection and disease." "A filtragem reaproveitada protege contra infeccao e doencas."))
[void]$localization.AppendLine((LocalizationLine "buffDrunkGrandpasLearningElixirDesc" "buffs" "Buff" "Clear thinking increases all profession XP by 20%." "A mente clara aumenta em 20% o XP de todos os oficios."))
[void]$localization.AppendLine((LocalizationLine "statPlayerExpGain" "ui_display" "Item stat" "Profession XP Gain" "Ganho de XP dos Oficios"))
[void]$localization.AppendLine((LocalizationLine "statShowPlayerExpGain" "ui_display" "Item stat" "Profession XP Gain" "Ganho de XP dos Oficios"))

[System.IO.File]::WriteAllText($localizationPath, $localization.ToString(), [System.Text.UTF8Encoding]::new($false))

$vanillaItemsPath = "C:\Program Files (x86)\Steam\steamapps\common\7 Days To Die\Data\Config\items.xml"
$itemsPatchPath = Join-Path $root "Config\items.xml"
$itemsPatch = [System.IO.File]::ReadAllText($itemsPatchPath)
$unlockByMarker = "`t<!-- FP_PROFESSION_UNLOCKEDBY_PATCHES -->"
$bonusItemsMarker = "`t<!-- FP_PROFESSION_BONUS_ITEMS -->"
$cleanupMarker = "`t<!-- FP_RAD_REMOVER_BUNDLE_CLEANUP -->"
$generatedIndex = -1
foreach ($generatedMarker in @($unlockByMarker, $bonusItemsMarker, $cleanupMarker)) {
	$index = $itemsPatch.IndexOf($generatedMarker, [System.StringComparison]::Ordinal)
	if ($index -ge 0 -and ($generatedIndex -lt 0 -or $index -lt $generatedIndex)) {
		$generatedIndex = $index
	}
}
if ($generatedIndex -ge 0) {
	$itemsPatch = $itemsPatch.Substring(0, $generatedIndex).TrimEnd() + "`r`n</configs>`r`n"
}

[xml]$vanillaItems = [System.IO.File]::ReadAllText($vanillaItemsPath)
$itemDefinitions = [System.Collections.Generic.Dictionary[string,bool]]::new([System.StringComparer]::OrdinalIgnoreCase)

function AddItemDefinitionsFromDocument {
	param([xml]$Document)

	foreach ($itemNode in $Document.SelectNodes("//item[@name]")) {
		$name = $itemNode.GetAttribute("name")
		if ([string]::IsNullOrWhiteSpace($name)) { continue }
		$hasUnlockedBy = $null -ne $itemNode.SelectSingleNode("property[@name='UnlockedBy']")
		if ($itemDefinitions.ContainsKey($name)) {
			$itemDefinitions[$name] = $itemDefinitions[$name] -or $hasUnlockedBy
		} else {
			$itemDefinitions[$name] = $hasUnlockedBy
		}
	}
}

function TryAddItemDefinitionsFromPath {
	param([string]$Path)

	try {
		[xml]$document = [System.IO.File]::ReadAllText($Path)
		AddItemDefinitionsFromDocument $document
	} catch {
		Write-Warning "Skipping item definition scan for '$Path': $($_.Exception.Message)"
	}
}

AddItemDefinitionsFromDocument $vanillaItems
$modsRoot = Split-Path -Parent $root
if (Test-Path -LiteralPath $modsRoot) {
	Get-ChildItem -LiteralPath $modsRoot -Recurse -File -Filter "items.xml" -ErrorAction SilentlyContinue |
		Where-Object { $_.FullName -notlike "$root*" } |
		ForEach-Object { TryAddItemDefinitionsFromPath $_.FullName }
}

$unlockSeen = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
$unlockBy = [System.Text.StringBuilder]::new()
[void]$unlockBy.AppendLine($unlockByMarker)
foreach ($profession in $professions) {
	for ($level = 1; $level -le 6; $level++) {
		$items = [string]$profession.Unlocks[$level]
		if ([string]::IsNullOrWhiteSpace($items)) { continue }

		foreach ($rawItem in ($items -split ',')) {
			$item = $rawItem.Trim()
			if ([string]::IsNullOrWhiteSpace($item)) { continue }

			$candidates = [System.Collections.Generic.List[string]]::new()
			[void]$candidates.Add($item)
			if ($item.EndsWith(":VariantHelper", [System.StringComparison]::OrdinalIgnoreCase)) {
				[void]$candidates.Add($item.Substring(0, $item.Length - ":VariantHelper".Length))
			}

			foreach ($candidate in $candidates) {
				if ([string]::IsNullOrWhiteSpace($candidate)) { continue }
				if (-not $unlockSeen.Add($candidate)) { continue }
				if (-not $itemDefinitions.ContainsKey($candidate)) { continue }

				$literal = EscapeXPathLiteral $candidate
				if ($itemDefinitions[$candidate]) {
					[void]$unlockBy.AppendLine("	<set xpath=`"/items/item[@name=$literal]/property[@name='UnlockedBy']/@value`">$($profession.Id)</set>")
				} else {
					[void]$unlockBy.AppendLine("	<append xpath=`"/items/item[@name=$literal]`">")
					[void]$unlockBy.AppendLine("		<property name=`"UnlockedBy`" value=`"$($profession.Id)`" />")
					[void]$unlockBy.AppendLine("	</append>")
				}
			}
		}
	}
}

$itemsPatch = $itemsPatch -replace "\s*</configs>\s*$", "`r`n$($unlockBy.ToString())</configs>`r`n"

$bonusItems = [System.Text.StringBuilder]::new()
[void]$bonusItems.AppendLine($bonusItemsMarker)
[void]$bonusItems.AppendLine('	<append xpath="/items">')
foreach ($profession in $professions) {
	for ($level = 1; $level -le 6; $level++) {
		$bonusItem = "fpBonus_$($profession.Id)_$level"
		[void]$bonusItems.AppendLine("		<item name=`"$bonusItem`">")
		[void]$bonusItems.AppendLine('			<property name="Extends" value="resourcePaper" />')
		[void]$bonusItems.AppendLine("			<property name=`"CustomIcon`" value=`"fp_profession_bonus_$level`" />")
		[void]$bonusItems.AppendLine('			<property name="CreativeMode" value="None" />')
		[void]$bonusItems.AppendLine('			<property name="SellableToTrader" value="false" />')
		[void]$bonusItems.AppendLine('			<property name="NoScrapping" value="true" />')
		[void]$bonusItems.AppendLine('			<property name="EconomicValue" value="0" />')
		[void]$bonusItems.AppendLine('			<property name="Stacknumber" value="1" />')
		[void]$bonusItems.AppendLine("			<property name=`"DescriptionKey`" value=`"${bonusItem}Desc`" />")
		[void]$bonusItems.AppendLine('		</item>')
	}
}
[void]$bonusItems.AppendLine('	</append>')

$itemsPatch = $itemsPatch -replace "\s*</configs>\s*$", "`r`n$($bonusItems.ToString())</configs>`r`n"

$cleanup = [System.Text.StringBuilder]::new()
[void]$cleanup.AppendLine($cleanupMarker)
$removedEmptyBundles = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
$bundleProperties = $vanillaItems.SelectNodes("//item//property[@name='Random_item' or @name='Create_item']")
foreach ($property in $bundleProperties) {
	$itemNode = $property.SelectSingleNode("ancestor::item[1]")
	$itemName = $itemNode.GetAttribute("name")
	$propertyName = $property.GetAttribute("name")
	$originalTokens = $property.GetAttribute("value") -split ','
	$cleanedTokens = $originalTokens | Where-Object {
		$_ -ne "modGunMeleeRadRemover" -and
		$_ -notmatch '^book' -and
		$_ -notmatch 'SkillMagazine' -and
		$_ -notmatch 'Schematic'
	}
	if ($cleanedTokens.Count -eq $originalTokens.Count) {
		continue
	}
	if ($cleanedTokens.Count -eq 0) {
		if ($removedEmptyBundles.Add($itemName)) {
			[void]$cleanup.AppendLine("	<remove xpath=`"/items/item[@name='$itemName']`" />")
		}
		continue
	}
	$cleaned = $cleanedTokens -join ','
	[void]$cleanup.AppendLine("	<set xpath=`"/items/item[@name='$itemName']//property[@name='$propertyName']/@value`">$cleaned</set>")
}

$itemsPatch = $itemsPatch -replace "\s*</configs>\s*$", "`r`n$($cleanup.ToString())</configs>`r`n"
[System.IO.File]::WriteAllText($itemsPatchPath, $itemsPatch, [System.Text.UTF8Encoding]::new($false))

$vanillaBlocksPath = "C:\Program Files (x86)\Steam\steamapps\common\7 Days To Die\Data\Config\blocks.xml"
$blocksPatchPath = Join-Path $root "Config\blocks.xml"
[xml]$vanillaBlocks = [System.IO.File]::ReadAllText($vanillaBlocksPath)
$blockDefinitions = [System.Collections.Generic.Dictionary[string,bool]]::new([System.StringComparer]::OrdinalIgnoreCase)

function AddBlockDefinitionsFromDocument {
	param([xml]$Document)

	foreach ($blockNode in $Document.SelectNodes("//block[@name]")) {
		$name = $blockNode.GetAttribute("name")
		if ([string]::IsNullOrWhiteSpace($name)) { continue }
		$hasUnlockedBy = $null -ne $blockNode.SelectSingleNode("property[@name='UnlockedBy']")
		if ($blockDefinitions.ContainsKey($name)) {
			$blockDefinitions[$name] = $blockDefinitions[$name] -or $hasUnlockedBy
		} else {
			$blockDefinitions[$name] = $hasUnlockedBy
		}
	}
}

function TryAddBlockDefinitionsFromPath {
	param([string]$Path)

	try {
		[xml]$document = [System.IO.File]::ReadAllText($Path)
		AddBlockDefinitionsFromDocument $document
	} catch {
		Write-Warning "Skipping block definition scan for '$Path': $($_.Exception.Message)"
	}
}

AddBlockDefinitionsFromDocument $vanillaBlocks
if (Test-Path -LiteralPath $modsRoot) {
	Get-ChildItem -LiteralPath $modsRoot -Recurse -File -Filter "blocks.xml" -ErrorAction SilentlyContinue |
		Where-Object { $_.FullName -notlike "$root*" } |
		ForEach-Object { TryAddBlockDefinitionsFromPath $_.FullName }
}

$blockUnlockSeen = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
$blocksPatch = [System.Text.StringBuilder]::new()
[void]$blocksPatch.AppendLine('<?xml version="1.0" encoding="UTF-8"?>')
[void]$blocksPatch.AppendLine('<configs>')
[void]$blocksPatch.AppendLine('	<!-- Generated profession links for block recipes so the Skills/W shortcut opens the right profession. -->')
[void]$blocksPatch.AppendLine('	<!-- FP_PROFESSION_BLOCK_UNLOCKEDBY_PATCHES -->')
foreach ($profession in $professions) {
	for ($level = 1; $level -le 6; $level++) {
		$items = [string]$profession.Unlocks[$level]
		if ([string]::IsNullOrWhiteSpace($items)) { continue }

		foreach ($rawItem in ($items -split ',')) {
			$item = $rawItem.Trim()
			if ([string]::IsNullOrWhiteSpace($item)) { continue }

			$candidates = [System.Collections.Generic.List[string]]::new()
			[void]$candidates.Add($item)
			if ($item.EndsWith(":VariantHelper", [System.StringComparison]::OrdinalIgnoreCase)) {
				[void]$candidates.Add($item.Substring(0, $item.Length - ":VariantHelper".Length))
			}

			foreach ($candidate in $candidates) {
				if ([string]::IsNullOrWhiteSpace($candidate)) { continue }
				if (-not $blockUnlockSeen.Add($candidate)) { continue }
				if (-not $blockDefinitions.ContainsKey($candidate)) { continue }

				$literal = EscapeXPathLiteral $candidate
				if ($blockDefinitions[$candidate]) {
					[void]$blocksPatch.AppendLine("	<set xpath=`"/blocks/block[@name=$literal]/property[@name='UnlockedBy']/@value`">$($profession.Id)</set>")
				} else {
					[void]$blocksPatch.AppendLine("	<append xpath=`"/blocks/block[@name=$literal]`">")
					[void]$blocksPatch.AppendLine("		<property name=`"UnlockedBy`" value=`"$($profession.Id)`" />")
					[void]$blocksPatch.AppendLine("	</append>")
				}
			}
		}
	}
}
[void]$blocksPatch.AppendLine('</configs>')
[System.IO.File]::WriteAllText($blocksPatchPath, $blocksPatch.ToString(), [System.Text.UTF8Encoding]::new($false))

Write-Output "Generated progression, world settings, and profession localization for $($professions.Count) professions."
