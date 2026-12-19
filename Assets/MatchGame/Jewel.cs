using UnityEngine;

namespace MatchThree
{
    public class Jewel : GamePiece
    {
        public enum Shape
        {
            Square,
            Circle,
            Diamond,
            Triangle,
            Hexagon,
            Capsule
        }

        [SerializeField] public Shape shape;
        [SerializeField] private Sprite[] sprites = new Sprite[6];
        [SerializeField] private Color[] colors = new Color[6];

        public static bool Match(Jewel jewelA, Jewel jewelB)
        {
            // If either shape is null, there's no match
            if (!jewelA || !jewelB)
                return false;

            return jewelA.shape == jewelB.shape;
        }
        
        public override void Initialise(Grid grid)
        {
            this.grid = grid;
            int shapeNum = Random.Range(0, 6);
            shape = (Shape)shapeNum;
            ApplyShape(shape);
            SnapToGrid();
        }

        private void OnValidate()
        {
            ApplyShape(shape);
        }

        private void ApplyShape(Shape shape)
        {
            Secure();
            spriteRenderer.sprite = sprites[(int)shape];
            colorBase = colors[(int)shape];
            spriteRenderer.color = colorBase;

            // This rescale and the switch statement is just to help give us nicer shapes while using base Unity sprites
            // You would not need any of this when working with real sprites from an artist
            spriteRenderer.transform.localScale = Vector3.one * 0.75f;
            
            switch (shape)
            {
                // None of these shapes need adjusting
                case Shape.Square:
                case Shape.Circle:
                case Shape.Hexagon:
                    break;
                // Diamond is secretly a square
                case Shape.Diamond:
                    spriteRenderer.transform.localEulerAngles = new Vector3(0, 0, 45);
                    spriteRenderer.transform.localScale = Vector3.one * 0.6f;
                    break;
                // Triangle needs a slight positional adjustment
                case Shape.Triangle:
                    spriteRenderer.transform.localPosition = new Vector3(0, -0.2f * spriteRenderer.transform.localScale.x, 0);
                    break;
                // Capsule needs to be stretched horizontally and squashed vertically to fit better
                case Shape.Capsule:
                    spriteRenderer.transform.localScale += Vector3.right * 0.15f;
                    spriteRenderer.transform.localScale -= Vector3.up * 0.3f;
                    break;
            }
        }
    }
}
