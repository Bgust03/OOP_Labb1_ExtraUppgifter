namespace OOP_Labb1_ExtraUppgifter
{
    internal class Triangle
    {
        public int _floor;
        public int _height;

        public int _lastSide;        
      
        public Triangle(int floor, int height, int lastSide)
        {
            _floor = floor;
            _height = height;
            _lastSide = lastSide;
        }

        public float GetArea()
        {
            return _floor * _height / 2; 
        }
        public int GetCircumference()
        {
            return _floor + _height + _lastSide;
        }
    }
}
