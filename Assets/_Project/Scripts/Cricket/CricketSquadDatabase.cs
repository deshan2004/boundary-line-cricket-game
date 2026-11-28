using System.Collections.Generic;
using UnityEngine;

namespace MobileRacing.Cricket
{
    public enum BowlingStyle
    {
        Fast,
        Medium,
        OffSpin,
        LegSpin
    }

    [System.Serializable]
    public struct CricketerProfile
    {
        public string name;
        public int jerseyNumber;
        public bool isLeftHanded;
        public BowlingStyle bowlingStyle;
        public int battingRating;
        public int bowlingRating;
    }

    /// <summary>
    /// Full 11-player international squads with batting order, handedness, and bowling styles.
    /// </summary>
    public static class CricketSquadDatabase
    {
        public static CricketerProfile[] GetSquad(CricketTeamId teamId)
        {
            switch (teamId)
            {
                case CricketTeamId.India:
                    return new CricketerProfile[]
                    {
                        new CricketerProfile { name = "R. Sharma", jerseyNumber = 45, isLeftHanded = false, bowlingStyle = BowlingStyle.OffSpin, battingRating = 92 },
                        new CricketerProfile { name = "Y. Jaiswal", jerseyNumber = 64, isLeftHanded = true, bowlingStyle = BowlingStyle.LegSpin, battingRating = 88 },
                        new CricketerProfile { name = "V. Kohli", jerseyNumber = 18, isLeftHanded = false, bowlingStyle = BowlingStyle.Medium, battingRating = 96 },
                        new CricketerProfile { name = "S. Yadav", jerseyNumber = 63, isLeftHanded = false, bowlingStyle = BowlingStyle.OffSpin, battingRating = 91 },
                        new CricketerProfile { name = "R. Pant", jerseyNumber = 17, isLeftHanded = true, bowlingStyle = BowlingStyle.OffSpin, battingRating = 87 },
                        new CricketerProfile { name = "H. Pandya", jerseyNumber = 33, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 85, bowlingRating = 82 },
                        new CricketerProfile { name = "R. Jadeja", jerseyNumber = 8, isLeftHanded = true, bowlingStyle = BowlingStyle.OffSpin, battingRating = 82, bowlingRating = 86 },
                        new CricketerProfile { name = "K. Yadav", jerseyNumber = 23, isLeftHanded = true, bowlingStyle = BowlingStyle.LegSpin, battingRating = 55, bowlingRating = 90 },
                        new CricketerProfile { name = "J. Bumrah", jerseyNumber = 93, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 48, bowlingRating = 97 },
                        new CricketerProfile { name = "M. Siraj", jerseyNumber = 73, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 42, bowlingRating = 88 },
                        new CricketerProfile { name = "A. Singh", jerseyNumber = 2, isLeftHanded = true, bowlingStyle = BowlingStyle.Fast, battingRating = 40, bowlingRating = 87 }
                    };

                case CricketTeamId.Australia:
                    return new CricketerProfile[]
                    {
                        new CricketerProfile { name = "T. Head", jerseyNumber = 62, isLeftHanded = true, bowlingStyle = BowlingStyle.OffSpin, battingRating = 92 },
                        new CricketerProfile { name = "M. Marsh", jerseyNumber = 8, isLeftHanded = false, bowlingStyle = BowlingStyle.Medium, battingRating = 88, bowlingRating = 78 },
                        new CricketerProfile { name = "S. Smith", jerseyNumber = 49, isLeftHanded = false, bowlingStyle = BowlingStyle.LegSpin, battingRating = 93 },
                        new CricketerProfile { name = "G. Maxwell", jerseyNumber = 32, isLeftHanded = false, bowlingStyle = BowlingStyle.OffSpin, battingRating = 90, bowlingRating = 82 },
                        new CricketerProfile { name = "M. Stoinis", jerseyNumber = 17, isLeftHanded = false, bowlingStyle = BowlingStyle.Medium, battingRating = 84, bowlingRating = 80 },
                        new CricketerProfile { name = "T. David", jerseyNumber = 85, isLeftHanded = false, bowlingStyle = BowlingStyle.OffSpin, battingRating = 85 },
                        new CricketerProfile { name = "A. Carey", jerseyNumber = 4, isLeftHanded = true, bowlingStyle = BowlingStyle.OffSpin, battingRating = 80 },
                        new CricketerProfile { name = "P. Cummins", jerseyNumber = 30, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 68, bowlingRating = 94 },
                        new CricketerProfile { name = "M. Starc", jerseyNumber = 56, isLeftHanded = true, bowlingStyle = BowlingStyle.Fast, battingRating = 58, bowlingRating = 95 },
                        new CricketerProfile { name = "A. Zampa", jerseyNumber = 88, isLeftHanded = false, bowlingStyle = BowlingStyle.LegSpin, battingRating = 42, bowlingRating = 91 },
                        new CricketerProfile { name = "J. Hazlewood", jerseyNumber = 38, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 38, bowlingRating = 93 }
                    };

                case CricketTeamId.England:
                    return new CricketerProfile[]
                    {
                        new CricketerProfile { name = "P. Salt", jerseyNumber = 61, isLeftHanded = false, bowlingStyle = BowlingStyle.OffSpin, battingRating = 89 },
                        new CricketerProfile { name = "J. Buttler", jerseyNumber = 63, isLeftHanded = false, bowlingStyle = BowlingStyle.OffSpin, battingRating = 93 },
                        new CricketerProfile { name = "W. Jacks", jerseyNumber = 22, isLeftHanded = false, bowlingStyle = BowlingStyle.OffSpin, battingRating = 86, bowlingRating = 78 },
                        new CricketerProfile { name = "H. Brook", jerseyNumber = 88, isLeftHanded = false, bowlingStyle = BowlingStyle.Medium, battingRating = 90 },
                        new CricketerProfile { name = "L. Livingstone", jerseyNumber = 23, isLeftHanded = false, bowlingStyle = BowlingStyle.LegSpin, battingRating = 85, bowlingRating = 80 },
                        new CricketerProfile { name = "S. Curran", jerseyNumber = 58, isLeftHanded = true, bowlingStyle = BowlingStyle.Fast, battingRating = 78, bowlingRating = 86 },
                        new CricketerProfile { name = "M. Ali", jerseyNumber = 18, isLeftHanded = true, bowlingStyle = BowlingStyle.OffSpin, battingRating = 80, bowlingRating = 84 },
                        new CricketerProfile { name = "J. Archer", jerseyNumber = 22, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 55, bowlingRating = 94 },
                        new CricketerProfile { name = "A. Rashid", jerseyNumber = 95, isLeftHanded = false, bowlingStyle = BowlingStyle.LegSpin, battingRating = 50, bowlingRating = 91 },
                        new CricketerProfile { name = "M. Wood", jerseyNumber = 33, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 42, bowlingRating = 92 },
                        new CricketerProfile { name = "R. Topley", jerseyNumber = 38, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 36, bowlingRating = 86 }
                    };

                default: // Sri Lanka
                    return new CricketerProfile[]
                    {
                        new CricketerProfile { name = "P. Nissanka", jerseyNumber = 18, isLeftHanded = false, bowlingStyle = BowlingStyle.OffSpin, battingRating = 90 },
                        new CricketerProfile { name = "K. Mendis", jerseyNumber = 13, isLeftHanded = false, bowlingStyle = BowlingStyle.LegSpin, battingRating = 89 },
                        new CricketerProfile { name = "K. Perera", jerseyNumber = 153, isLeftHanded = true, bowlingStyle = BowlingStyle.OffSpin, battingRating = 87 },
                        new CricketerProfile { name = "C. Asalanka", jerseyNumber = 72, isLeftHanded = true, bowlingStyle = BowlingStyle.OffSpin, battingRating = 88, bowlingRating = 76 },
                        new CricketerProfile { name = "A. Mathews", jerseyNumber = 69, isLeftHanded = false, bowlingStyle = BowlingStyle.Medium, battingRating = 84, bowlingRating = 80 },
                        new CricketerProfile { name = "D. Shanaka", jerseyNumber = 7, isLeftHanded = false, bowlingStyle = BowlingStyle.Medium, battingRating = 83, bowlingRating = 79 },
                        new CricketerProfile { name = "W. Hasaranga", jerseyNumber = 49, isLeftHanded = false, bowlingStyle = BowlingStyle.LegSpin, battingRating = 79, bowlingRating = 94 },
                        new CricketerProfile { name = "M. Theekshana", jerseyNumber = 61, isLeftHanded = false, bowlingStyle = BowlingStyle.OffSpin, battingRating = 54, bowlingRating = 91 },
                        new CricketerProfile { name = "D. Chameera", jerseyNumber = 5, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 44, bowlingRating = 89 },
                        new CricketerProfile { name = "M. Pathirana", jerseyNumber = 81, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 38, bowlingRating = 93 },
                        new CricketerProfile { name = "N. Thushara", jerseyNumber = 53, isLeftHanded = false, bowlingStyle = BowlingStyle.Fast, battingRating = 36, bowlingRating = 88 }
                    };
            }
        }
    }
}
