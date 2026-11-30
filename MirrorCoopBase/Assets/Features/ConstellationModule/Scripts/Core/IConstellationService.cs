namespace Features.ConstellationModule.Scripts.Core {
    public interface IConstellationService {
        // The reveal starts no earlier than the minimum delay from now (an old figure's fade may make it wait longer).
        public void ServerShow(string constellationId, float minimumDelaySeconds = 0f);
        public void ServerShowAll();
        // Every catalog constellation's stars light up, with no line drawn.
        public void ServerShowAllStars();
        public void ServerHide();
    }
}
