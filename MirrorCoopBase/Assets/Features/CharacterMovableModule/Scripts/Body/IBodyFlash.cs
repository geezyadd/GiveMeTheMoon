using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Body {
    // A player's body that can light up for a moment, whoever asks for it. On this peer only.
    public interface IBodyFlash {
        // The colour is added to the body's own like an emission (it may be HDR) and dies down over the seconds.
        public void Flash(Color color, float seconds);
    }
}
