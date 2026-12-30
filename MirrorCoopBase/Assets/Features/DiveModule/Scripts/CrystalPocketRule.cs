using System;

namespace Features.DiveModule {
    // A player's pocket holds only so many crystals, whatever each is worth. Pure.
    public static class CrystalPocketRule {
        // How many of the offered crystals still fit.
        public static int Fitting(int offered, int carried, int capacity) =>
            Math.Max(0, Math.Min(offered, capacity - carried));

        // What some of the crystals are worth out of all of them; all of them are worth everything.
        public static long WorthOf(int crystals, int all, long worth) =>
            crystals >= all ? worth : worth * crystals / all;

        // How many crystals are left after some of the worth was sold: the same share, none only when nothing is left.
        public static int LeftAfterSale(int carried, long worth, long sold) {
            long left = worth - sold;
            return left <= 0 ? 0 : (int)((carried * left + worth - 1) / worth);
        }
    }
}
