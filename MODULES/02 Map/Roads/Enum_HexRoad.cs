/////////////////////////////////////////////////////////////////////////////////
//
//	RoadDirection.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Направление дороги
//			    
/////////////////////////////////////////////////////////////////////////////////

namespace MG_HexGameTBS.Road
{
    public enum RoadDirection
    {
        None, A, B, C, D, E, F, AB, AC, AD, AE, AF, BC, BD, BE, BF, CD, CE, CF, DE, DF, EF, ABC, ABD,
        ABE, ABF, ACD, ACE, ACF, ADE, ADF, AEF, BCD, BCE, BCF, BDE, BDF, BEF, CDE, CDF, CEF, DEF, CDEF,
        BDEF, BCEF, BCDF, BCDE, ADEF, ACEF, ACDF, ACDE, ABEF, ABDF, ABDE, ABCF, ABCE, ABCD, BCDEF,
        ACDEF, ABDEF, ABCEF, ABCDF, ABCDE, ABCDEF, Circle
    }

    public enum RoadCategory
    {
        None, DirtRoad, Highway, RailRoad
    }
}