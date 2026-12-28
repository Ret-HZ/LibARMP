using System;
using System.Reflection;

namespace LibARMP
{
    [Serializable]
    public class ArmpTableIndexer : ArmpTableBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArmpTableIndexer"/> class and populates it with the properties of the source <see cref="ArmpTableBase"/>.
        /// </summary>
        /// <param name="parentTable">The parent <see cref="ArmpTable"/>.</param>
        /// <param name="armpTable">The source <see cref="ArmpTableBase"/> object.</param>
        internal ArmpTableIndexer(ArmpTable parentTable, ArmpTableBase armpTable) : base()
        {
            this.ParentTable = parentTable;

            var srcProperties = armpTable.GetType().GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            var dstProperties = this.GetType().GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

            foreach (var srcProp in srcProperties)
            {
                foreach (var dstProp in dstProperties)
                {
                    if (srcProp.Name == dstProp.Name && srcProp.PropertyType == dstProp.PropertyType)
                    {
                        dstProp.SetValue(this, srcProp.GetValue(armpTable));
                        break;
                    }
                }
            }
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="ArmpTableIndexer"/> class.
        /// </summary>
        /// <param name="parentTable">The parent <see cref="ArmpTable"/> this indexer table is being created for. It will match the format version and storage mode.</param>
        /// <remarks><para>The indexer will not be automatically assigned to the parent table upon creation.</para><para><b>Constructor intended for Dragon Engine tables only</b></para></remarks>
        public ArmpTableIndexer(ArmpTable parentTable) : base()
        {
            ArmpTableInfo info = new ArmpTableInfo();

            info.FormatVersion = parentTable.TableInfo.FormatVersion;
            info.StorageMode = StorageMode.Column;
            info.HasEntryNames = true;
            info.HasColumnNames = false;
            info.HasOrderedEntries = false;
            info.HasOrderedColumns = false;
            info.HasBlankCellFlags = false;
            info.HasExtraFieldInfo = false;
            info.HasGameVarColumns = false;

            // It is always true for DE v1
            if (info.FormatVersion == Version.DragonEngineV1)
                info.HasMemberInfo = true;
            
            else if (info.FormatVersion == Version.DragonEngineV2)
                info.TableID = 0;

            TableInfo = info;

            AddColumn<UInt32>("0");
            AddColumn<ArmpTable>("1");
            AddColumn<UInt32>("2");

            if (info.FormatVersion == Version.DragonEngineV2)
                SetStorageMode(parentTable.TableInfo.StorageMode);
        }


        /// <summary>
        /// The parent table of this indexer table.
        /// </summary>
        public ArmpTable ParentTable { get; internal set; }



        /// <summary>
        /// Creates a copy of this indexer table.
        /// </summary>
        /// <param name="copyEntries">Should entries be copied? Default value is <see langword="true"/>.</param>
        /// <returns>A copy of this <see cref="ArmpTableIndexer"/>.</returns>
        public new ArmpTableIndexer Copy (bool copyEntries = true)
        {
            ArmpTableIndexer copy = new ArmpTableIndexer(ParentTable, base.Copy(copyEntries));
            return copy;
        }
    }
}
