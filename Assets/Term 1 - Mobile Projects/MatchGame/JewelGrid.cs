using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace MatchThree
{
    // Declare a game grid implementation which uses the type Jewel 
    public class JewelGrid : GameGrid<Jewel>
    {
        // Minimum number of jewels required for a combo
        public const int comboMin = 3;

        public UnityEvent<int> onScore;

        // Track any current horizontal or vertical matches after a piece is moved
        private List<Jewel> jewelsScoredInRow = new();

        // Track all jewels confirmed as matching, regardless of axis
        private List<Jewel> allJewelsScored = new();

        public override void FillGrid()
        {
            // Because our game grid is centered around (0,0), we iterate from -gridSizeHalf to +gridSizeHalf
            for (int x = -gridSizeHalf; x < gridSizeHalf + 1; x++)
            {
                // Same concept with the vertical axis
                for (int y = gridSizeHalf; y > -gridSizeHalf - 1; y--)
                {
                    // Instantiate a new piece at the current grid coordinate
                    // This will return the specific type of game piece (T) rather than a generic GameObject
                    Jewel piecePlaced = Instantiate(prefabPiece, new(x, y), Quaternion.identity, transform);

                    // Initialise the piece with the grid it belongs to
                    // We can do this because we know T is a type of GamePiece
                    piecePlaced.Initialise(grid);

                    // Determine the physical coordinate for this piece in the grid
                    Vector3Int coord = new Vector3Int(x, y);

                    // Assign the piece in memory to the corresponding grid coordinate
                    AssignAndSnapToCoord(piecePlaced, coord);
                }
            }
        }

        protected override void OnPiecePlacementBefore(Vector3Int coordPlacement)
        {
            // We must move any piece in the new location, to the old location

            // Get the piece which is being displaced at the new cell
            // Thanks to generics, we don't need to cast the returned piece to Jewel
            Jewel displacedPiece = GetPieceAtCoord(coordPlacement);

            // If there isn't one, nothing needs to happen
            if (!displacedPiece)
                return;

            // Move the displaced piece to the old cell
            AssignAndSnapToCoord(displacedPiece, coordPickup);

            // Check neighbours at the old cell
            CheckNeighbours(coordPickup);
        }

        protected override void OnPiecePlacementAfter(Vector3Int coordPlacement)
        {
            // Check the new cell for neighbours
            CheckNeighbours(coordPlacement);
        }

        // Check two neighbouring cells in a given direction recursively for matches
        private void CheckNeighbour(Vector3Int coordStart, Vector3Int direction)
        {
            // Calculate the neighbour coordinate
            Vector3Int coordNeighbour = coordStart + direction;

            // If the neighbour is not valid, stop
            if (!ValidCoord(coordNeighbour))
            {
                return;
            }

            // Get both pieces
            Jewel jewelStart = GetPieceAtCoord(coordStart);
            Jewel jewelNeighbour = GetPieceAtCoord(coordNeighbour);

            // If they match...
            if (Jewel.Match(jewelStart, jewelNeighbour))
            {
                // Add the new piece to the scoring list
                jewelsScoredInRow.Add(jewelNeighbour);

                // Check that piece's neighbour in the same direction
                CheckNeighbour(coordNeighbour, direction);
            }
        }

        private void CheckNeighbours(Vector3Int coordStart)
        {
            // This function calls CheckNeighbour, which then recursively calls itself if a matching neighbour is found
            // We need to check in all four directions, and confirm a match horizontally or vertically
            // Matching neighbours on one axis will be checked and added to jewelsScoredInRow
            // If this list contains enough jewels, we move them to a separate list for scoring
            // Then we repeat this process for the other axis
            // At the end, all jewels on the scoring list will be considered for scoring


            // Make sure the lists are clear
            allJewelsScored.Clear();
            jewelsScoredInRow.Clear();

            // Get the jewel at the starting coordinate
            Jewel jewelStart = GetPieceAtCoord(coordStart);

            // Check neighbours on the horizontal axis (this will add them to jewelsScoredInRow)
            CheckNeighbour(coordStart, Vector3Int.right);
            CheckNeighbour(coordStart, Vector3Int.left);

            // If we got enough jewels in a row horizontally, add the jewels to the scoring list
            // 'comboMin - 1' because we are excluding the starting jewel from the list
            if (jewelsScoredInRow.Count >= comboMin - 1)
            {
                allJewelsScored.AddRange(jewelsScoredInRow);
            }

            // Clear the list before checking the vertical axis
            jewelsScoredInRow.Clear();
            CheckNeighbour(coordStart, Vector3Int.up);
            CheckNeighbour(coordStart, Vector3Int.down);

            // Again, validate if we scored
            if (jewelsScoredInRow.Count >= comboMin - 1)
            {
                allJewelsScored.AddRange(jewelsScoredInRow);
            }

            // Add the starting jewel to the list of jewels to be scored
            allJewelsScored.Add(jewelStart);

            // If we don't have enough jewels for a combo, we can exit early
            if (allJewelsScored.Count < comboMin)
                return;

            // Signal that points were scored
            onScore.Invoke(allJewelsScored.Count);

            // Take action on each of the scored jewels
            foreach (Jewel jewel in allJewelsScored)
            {
                Destroy(jewel.gameObject);
            }

            ////// TEACHER! Discuss - this is probably not the best or cleanest implementation:
            /// You can't tell just from this method how the method works
            /// You need to look at CheckNeighbour to understand the full logic
            /// It's especially important to leave comments in situations like this
            /// The list lives in permanent memory instead of only when we need it
            /// We will talk more about "permanent" and "non-permanent" memory in a later lesson
            /// Because the list is permanent, we must manually clear it, which is error prone
            /// Encourage the learners to consider ways we could improve this system
        }
    }
}