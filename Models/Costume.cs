namespace ZortSkinChanger.Models
{
    public class Costume
    {
        public string name;
        public string playerMat;
        public Riggable riggable;
        public MultiRiggable multiRiggable;

        public Costume(string name, string playerMat, Riggable riggable, MultiRiggable multiRiggable = null)
        {
            this.name = name;
            this.playerMat = playerMat;
            this.riggable = riggable;
            this.multiRiggable = multiRiggable;
        }
    }
}
