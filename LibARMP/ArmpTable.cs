using System;
using System.Reflection;

namespace LibARMP
{
    [Serializable]
    public class ArmpTable : ArmpTableBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArmpTable"/> class.
        /// </summary>
        internal ArmpTable() : base()
        {

        }


        /// <summary>
        /// Initializes a new instance of the <see cref="ArmpTable"/> class.
        /// </summary>
        /// <param name="parentARMP">The <see cref="ARMP"/> this table is being created for. It will match the format version.</param>
        /// <param name="hasEntryNames">If the table has entry names.</param>
        /// <param name="hasColumnNames">If the table has column names.</param>
        /// <param name="hasColumnMetadata">If the table supports column metadata.</param>
        /// <remarks><b>Constructor intended for Old Engine tables only</b></remarks>
        public ArmpTable(ARMP parentARMP, bool hasEntryNames, bool hasColumnNames, bool hasColumnMetadata) : base()
        {
            ArmpTableInfo info = new ArmpTableInfo();

            info.FormatVersion = parentARMP.FormatVersion;
            info.StorageMode = StorageMode.Column;
            info.HasEntryNames = hasEntryNames;
            info.HasColumnNames = hasColumnNames;
            info.HasColumnMetadata = hasColumnMetadata;
            
            TableInfo = info;
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="ArmpTable"/> class.
        /// </summary>
        /// <param name="parentARMP">The <see cref="ARMP"/> this table is being created for. It will match the format version.</param>
        /// <param name="hasEntryNames">If the table has entry names.</param>
        /// <param name="hasColumnNames">If the table has column names.</param>
        /// <param name="hasOrderedEntries">If the display order of entries on the table differs from their IDs.</param>
        /// <param name="hasOrderedColumns">If the display order of columns on the table differs from their IDs.</param>
        /// <param name="hasBlankCellFlags">If the table has flags marking blank cells.</param>
        /// <param name="hasExtraFieldInfo">If the table has additional field info (varies between format versions).</param>
        /// <param name="hasGameVarColumns">If the table has any columns that are also columns in game_var.</param>
        /// <remarks><b>Constructor intended for Dragon Engine tables only</b></remarks>
        public ArmpTable(ARMP parentARMP, bool hasEntryNames, bool hasColumnNames, bool hasOrderedEntries, bool hasOrderedColumns,
            bool hasBlankCellFlags, bool hasExtraFieldInfo, bool hasGameVarColumns) : base()
        {
            ArmpTableInfo info = new ArmpTableInfo();

            info.FormatVersion = parentARMP.FormatVersion;
            info.StorageMode = StorageMode.Column;
            info.HasEntryNames = hasEntryNames;
            info.HasColumnNames = hasColumnNames;
            info.HasOrderedEntries = hasOrderedEntries;
            info.HasOrderedColumns = hasOrderedColumns;
            info.HasBlankCellFlags = hasBlankCellFlags;
            info.HasExtraFieldInfo = hasExtraFieldInfo;
            info.HasGameVarColumns = hasGameVarColumns;

            // It is always true for DE v1
            if (info.FormatVersion == Version.DragonEngineV1)
                info.HasMemberInfo = true;

            TableInfo = info;
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="ArmpTable"/> class and populates it with the properties of the source <see cref="ArmpTableBase"/>.
        /// </summary>
        /// <param name="armpTable">The source <see cref="ArmpTableBase"/> object.</param>
        internal ArmpTable(ArmpTableBase armpTable) : this()
        {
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
        /// The indexer for this table.
        /// </summary>
        public ArmpTableIndexer Indexer { get; internal set; }



        /// <summary>
        /// Creates a copy of this table. This includes the indexer table if one exists.
        /// </summary>
        /// <param name="copyEntries">Should entries be copied? Default value is <see langword="true"/>.</param>
        /// <returns>A copy of this <see cref="ArmpTable"/>.</returns>
        public new ArmpTable Copy (bool copyEntries = true)
        {
            ArmpTable copy = new ArmpTable(base.Copy(copyEntries));

            if (copy.TableInfo.HasIndexerTable)
            {
                copy.Indexer = Indexer.Copy(copyEntries);
            }

            return copy;
        }


        /// <summary>
        /// Set the indexer for this table.
        /// </summary>
        /// <param name="indexer">The new indexer. Setting it to <see langword="null"/> removes the existing indexer.</param>
        /// <remarks><b>DRAGON ENGINE ONLY</b></remarks>
        public void SetIndexer(ArmpTableIndexer indexer)
        {
            if (!this.TableInfo.FormatIsDragonEngine) return;
            if (indexer != null)
            {
                // The indexer must have the same storage mode as its parent table
                if (indexer.TableInfo.FormatVersion == Version.DragonEngineV2)
                    indexer.SetStorageMode(this.TableInfo.StorageMode);
                Indexer = indexer;
                this.TableInfo.HasIndexerTable = true;
                Indexer.ParentTable = this;
            }
            else
            {
                Indexer = null;
                this.TableInfo.HasIndexerTable = false;
            }
        }
    }
}
