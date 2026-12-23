namespace Features.DiveModule.BlackHole {
    // How far open the black hole looks at one moment.
    public readonly struct DiveBlackHoleLook {
        public readonly float Core;
        public readonly float Disc;
        public readonly float Lens;
        public readonly float Flash;
        public readonly float Ring;
        public readonly float RingLight;

        public DiveBlackHoleLook(float core, float disc, float lens, float flash, float ring, float ringLight) {
            Core = core;
            Disc = disc;
            Lens = lens;
            Flash = flash;
            Ring = ring;
            RingLight = ringLight;
        }
    }
}
