namespace Features.DiveModule.Sectors {
    // What a whole rock of a size class gives once it and every piece it falls apart into are broken (pure).
    public readonly struct DiveRockWorth {
        public readonly int Money;
        public readonly int Experience;

        public DiveRockWorth(int money, int experience) {
            Money = money;
            Experience = experience;
        }

        public static DiveRockWorth Of(DiveAsteroidFieldConfiguration configuration, int classIndex) =>
            Of(configuration, classIndex, configuration.SizeClasses.Length);

        // The depth ends a class that by mistake falls apart into itself.
        private static DiveRockWorth Of(DiveAsteroidFieldConfiguration configuration, int classIndex, int depth) {
            DiveAsteroidSizeClass rock = configuration.SizeClasses[classIndex];
            int money = rock.CrystalCount * rock.CrystalPrice;
            int piece = string.IsNullOrEmpty(rock.ShardClassName) ? -1 : configuration.FindSizeClass(rock.ShardClassName);
            if (piece < 0 || depth <= 0)
                return new DiveRockWorth(money, rock.Experience);

            DiveRockWorth each = Of(configuration, piece, depth - 1);
            return new DiveRockWorth(money + rock.ShardCount * each.Money, rock.Experience + rock.ShardCount * each.Experience);
        }
    }
}
