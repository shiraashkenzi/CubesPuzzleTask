namespace HappyCubeBlueExample.Models {
    public class CubeNetPosition {
        public int Id { get; }
        public string Name { get; }
        public CubeNetPosition(int id, string name) {
            Id = id;
            Name = name;
        }
    }
}