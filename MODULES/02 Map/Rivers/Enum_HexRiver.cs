/////////////////////////////////////////////////////////////////////////////////
//
//	Enum_HexRiver.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Энумераторы рек
//			    
/////////////////////////////////////////////////////////////////////////////////

namespace MG_HexGameTBS.River
{
    public enum RiverDirection
    {
        None, A, B, C, D, E, F, AB, AC, AD, AE, AF, BC, BD, BE, BF, CD, CE, CF, DE, DF, EF, ABC, ABD,
        ABE, ABF, ACD, ACE, ACF, ADE, ADF, AEF, BCD, BCE, BCF, BDE, BDF, BEF, CDE, CDF, CEF, DEF, CDEF,
        BDEF, BCEF, BCDF, BCDE, ADEF, ACEF, ACDF, ACDE, ABEF, ABDF, ABDE, ABCF, ABCE, ABCD, BCDEF,
        ACDEF, ABDEF, ABCEF, ABCDF, ABCDE, ABCDEF, Circle
    }

    public enum LiquidType
    {
        None, Water, Toxic, Lava
    }

    public enum RiverBetweenCellsDirection
    {
        None, A, B, C, D, E, F, AB, AC, AD, AE, AF, BC, BD, BE, BF, CD, CE, CF, DE, DF, EF, ABC, ABD,
        ABE, ABF, ACD, ACE, ACF, ADE, ADF, AEF, BCD, BCE, BCF, BDE, BDF, BEF, CDE, CDF, CEF, DEF, CDEF,
        BDEF, BCEF, BCDF, BCDE, ADEF, ACEF, ACDF, ACDE, ABEF, ABDF, ABDE, ABCF, ABCE, ABCD, BCDEF,
        ACDEF, ABDEF, ABCEF, ABCDF, ABCDE, ABCDEF
    }
}