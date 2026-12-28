using System;

namespace LibARMP
{
    public class ARMP
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ARMP"/> class.
        /// </summary>
        internal ARMP ()
        {

        }


        /// <summary>
        /// Initializes a new instance of the <see cref="ARMP"/> class.
        /// </summary>
        /// <param name="formatVersion">The format version to use.</param>
        /// <param name="createBasicMainTable">If the newly created <see cref="ARMP"/> should have a basic main table already created.</param>
        /// <exception cref="NotSupportedException">The supplied format version is invalid or not supported.</exception>
        public ARMP (Version formatVersion, bool createBasicMainTable = true)
        {
            switch (formatVersion)
            {
                case LibARMP.Version.OldEngine:
                case LibARMP.Version.OldEngineIshin:
                case LibARMP.Version.DragonEngineV1:
                    {
                        Version = 1;
                        Revision = 12;
                        break;
                    }
                case LibARMP.Version.DragonEngineV2:
                    {
                        Version = 2;
                        Revision = 0;
                        break;
                    }
                default:
                    {
                        throw new NotSupportedException("The supplied version is not supported.");
                    }
            }

            FormatVersion = formatVersion;

            if (createBasicMainTable)
            {
                if (FormatVersion == LibARMP.Version.OldEngine || FormatVersion == LibARMP.Version.OldEngineIshin)
                {
                    MainTable = new ArmpTable(this, true, true, true);
                }
                else
                {
                    MainTable = new ArmpTable(this, true, true, true, true, false, false, false);
                }
            }
        }


        /// <summary>
        /// Gets the version number.
        /// </summary>
        public Int16 Version { get; internal set; }

        /// <summary>
        /// Gets the revision number.
        /// </summary>
        public Int16 Revision { get; internal set; }

        /// <summary>
        /// Which specific version it is using.
        /// </summary>
        /// <remarks><para>Version and Revision numbers are shared between multiple different format versions.</para></remarks>
        public Version FormatVersion { get; internal set; }

        /// <summary>
        /// The <see cref="ARMP"/> file's main table.
        /// </summary>
        internal ArmpTable MainTable { get; set; }



        /// <summary>
        /// Gets this <see cref="ARMP"/> file's main table.
        /// </summary>
        /// <returns>An <see cref="ArmpTable"/> object.</returns>
        public ArmpTable GetMainTable()
        {
            return MainTable;
        }


        /// <summary>
        /// Sets this <see cref="ARMP"/> file's main table.
        /// </summary>
        /// <param name="table">The <see cref="ArmpTable"/> to set as this <see cref="ARMP"/> file's main table.</param>
        /// <exception cref="NotSupportedException">The supplied table has a different format version from this <see cref="ARMP"/> file.</exception>
        public void SetMainTable(ArmpTable table)
        {
            if (table.TableInfo.FormatVersion != FormatVersion)
                throw new NotSupportedException($"The table's format version \"{table.TableInfo.FormatVersion}\" does not match the expected \"{FormatVersion}\" version for this ARMP.");
            MainTable = table;
        }
    }
}
