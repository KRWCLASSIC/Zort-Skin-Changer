using UnityEngine;

namespace ZortSkinChanger.Models
{
    public class Riggable
    {
        public Vector3 position;
        public Vector3 scale;
        public string rootBone;
        public string riggableName;

        public Riggable(Vector3 position, Vector3 scale, string rootBone, string riggableName)
        {
            this.position = position;
            this.scale = scale;
            this.rootBone = rootBone;
            this.riggableName = riggableName;
        }
    }
}
