namespace LibARMP
{
    /// <summary>
    /// Format version.
    /// </summary>
    public enum Version
    {
        /// <summary>
        /// Unknown version.
        /// </summary>
        Unknown,

        /// <summary>
        /// Dragon Engine v1 (Yakuza 6, Yakuza Kiwami 2, Fist of the North Star: Lost Paradise)
        /// </summary>
        DragonEngineV1,

        /// <summary>
        /// Dragon Engine v2 (Judgment and games released after it)
        /// </summary>
        DragonEngineV2,

        /// <summary>
        /// Old Engine (Yakuza 0, Yakuza Kiwami 1, Fist of the North Star: Lost Paradise)
        /// </summary>
        OldEngine,

        /// <summary>
        /// Old Engine (龍が如く 維新！ / Ishin only)
        /// </summary>
        OldEngineIshin,
    }
}
