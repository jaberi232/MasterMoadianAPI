using Dapper;
using MSI.Domain.Entities.Sitam;
using MSI.Domain.Interfaces;

namespace MSI.Infra.Data.Oracle.Repositories
{
    public class SitamRepository : ISitamRepository
    {
        #region Constructor

        private readonly OracleConnectionFactory _oracleConnection;
   

        public SitamRepository(OracleConnectionFactory oracleConnection)
        {
            _oracleConnection = oracleConnection;
        }

        #endregion

        #region GetAllGoodAsync

        public async Task<List<SitamGood>> GetAllGoodAsync()
        {
            using var connection = _oracleConnection.Create();

            var sql = $@"  SELECT
            ID                         AS Id,
            CODE                       AS Code,
            TITLE                      AS Title,
            BNK_GOOD_UNIT_ID           AS BnkGoodUnitId,
            BNK_GOOD_TYPE_PARENT_ID    AS BnkGoodTypeParentId,
            GEN_SECURITY_DATA_ID       AS GenSecurityDataId,
            DISC                       AS Disc,
            WIDTH                      AS Width,
            LENGTH                     AS Length,
            NOT_PLAQUABLE              AS NotPlaquable,
            WAREHOUSE_BALANCE          AS WarehouseBalance,
            IS_SPECIAL                 AS IsSpecial,
            BENEFICIAL_AGE             AS BeneficialAge,
            IS_CHAP                    AS IsChap,
            IS_VEHICLABLE              AS IsVehiclable,
            ORDER_POINT                AS OrderPoint,
            ORDER_LOT_SIZE             AS OrderLotSize,
            MAX_INVENTORY              AS MaxInventory,
            MIN_INVENTORY              AS MinInventory,
            BNK_GOOD_TYPE_GROUP_ID     AS BnkGoodTypeGroupId,
            BNK_BASE_TYPE_ID           AS BnkBaseTypeId,
            BNK_ITEM_ID                AS BnkItemId,
            MTD_BUDJET_TYPE_ID         AS MtdBudjetTypeId,
            DEPRECIATION_GROUP         AS DepreciationGroup,
            ASSET_GROUP                AS AssetGroup,
            DEPRECIATION_GROUP_CODE    AS DepreciationGroupCode,
            ASSET_GROUP_CODE           AS AssetGroupCode,
            CONSUMPTION                AS Consumption,
            IS_CONFIRMED               AS IsConfirmed,
            OLD_GOOD                   AS OldGood,
            REQUESTABLE                AS Requestable,
            IS_INFORMATIC              AS IsInformatic,
            IS_ACTIVE                  AS IsActive
         FROM BNK_GOOD_TYPE
         WHERE CODE NOT IN (
         '3031530','3032630','3036410','3037150','3038100','3014100','3018640','3018820','3019050','3019230','3019440','3019660','3019780','3022110','3022240',
         '3022340','3022430','3023140','3024040','3025060','3027090','3028070','3028380','3028530','3028680','3029170','3030060','3031150','3031250','3031430',
         '3032140','3032270','3032390','3032510','3032760','3032900','3033030','3033130','3034550','3035100','3035380','3036020','3036330','3037040','3037190',
         '3037341','3037570','3037710','3038060','3014050','3014080','3014110','3014130','3014160','3014170','3014180','3014300','3014310','3014430','3014440',
         '3016000','3017010','3017210','3017300','3017310','3018000','3018040','3018060','3018080','3018100','3018150','3018160','3018170','3018190','3018210',
         '3018220','3018250','3018270','3018350','3018400','3018500','3018510','3018540','3018550','3018560','3018580','3018590','3018620','3018650','3018760',
         '3018770','3018780','3018790','3018810','3018870','3018880','3019000','3019010','3019150','3019160','3019190','3019210','3019220','3019240','3019260',
         '3019390','3019400','3019450','3019460','3019470','3019480','3019500','3019510','3019530','3019560','3019580','3019590','3019600','3019710','3019720',
         '3019730','3019740','3019750','3019760','3019770','3019800','3020010','3020090','3020180','3020230','3020240','3020290','3020320','3020330','3021010',
         '3021050','3021060','3021070','3021080','3021130','3021140','3022000','3022020','3022070','3022090','3022100','3022120','3022140','3022150','3022180',
         '3022190','3022200','3022250','3022260','3022290','3022300','3022310','3022350','3022360','3022370','3022380','3022390','3022400','3022410','3022420',
         '3022480','3022490','3022500','3022520','3023010','3023020','3023050','3023070','3023090','3023130','3023170','3023200','3023330','3024020','3024030',
         '3024050','3024100','3024120','3025000','3025020','3025080','3025110','3025130','3026080','3026090','3026120','3026130','3026140','3026170','3026180',
         '3026190','3026220','3026230','3026310','3026320','3026360','3026380','3027010','3027050','3027080','3027110','3027150','3027160','3028010','3028170',
         '3028180','3028190','3028200','3028280','3028290','3028300','3028310','3028330','3028390','3028400','3028410','3028420','3028520','3028580','3028610',
         '3028650','3028660','3028670','3028690','3029000','3029030','3029040','3029060','3029070','3029090','3029120','3029130','3029160','3029190','3030070',
         '3030090','3030150','3030170','3028630','3030260','3030270','3030290','3030310','3031070','3031090','3031100','3031110','3031120','3031140','3031160',
         '3031210','3031230','3031400','3031410','3031460','3031470','3032060','3032120','3032150','3032230','3032240','3032250','3032260','3032330','3032400',
         '3032410','3032420','3032430','3032440','3032480','3032500','3032530','3032540','3032590','3032600','3032750','3032790','3032800','3032820','3032830',
         '3032880','3032890','3032910','3032940','3032960','3032970','3032990','3033010','3033040','3033050','3033070','3033080','3033100','3033120','3033140',
         '3033160','3033210','3033220','3033230','3033240','3033250','3033270','3034330','3034510','3034520','3035110','3035120','3035210','3035220','3035240',
         '3035250','3035280','3035300','3035310','3035330','3035390','3035440','3035490','3035550','3035560','3035570','3036000','3036040','3036120','3036190',
         '3036230','3036290','3036340','3036350','3036370','3037000','3037010','3037060','3037090','3037100','3037110','3037120','3037200','3037220','3037250',
         '3037280','3037300','3037320','3037330','3037340','3037390','3037410','3037450','3037470','3037500','3037510','3037520','3037540','3037560','3037620',
         '3037630','3037660','3037700','3037720','3037730','3037740','3037760','3037770','3037780','3038080','3038230','3038250','1015036','3016970','3018050',
         '3018570','3020310','99999999','3022050','3022530','3023060','3023150','3023220','3023320','3025010','3029020','3029080','3029140','3030080','3018260',
         '3018310','3018610','3019140','3019180','3019280','3019350','3014250','3031190','3035780','3036180','3036320','3036400','3037420','3037460','3037480',
         '3037530','3037640','3037690','3037750','3038330','0','50060055','1025960','1004177','40404040','00000'
         ) AND (
           BNK_GOOD_TYPE_PARENT_ID IN (1, 2, 3, 4)
           OR
           (
               BNK_GOOD_TYPE_PARENT_ID = 5
               AND CODE LIKE '60%'
               AND TITLE NOT IN ('نامشخص', 'بدون شرح', 'fggjfj', 'تست ع')
               AND ID > 15499
           )
         )";

            var result = await connection.QueryAsync<SitamGood>(sql);

            return result.ToList();
        }

        #endregion

        #region GetAllUnitTypeAsync

        public async Task<List<SitamUnitType>> GetAllUnitTypeAsync()
        {
            using var connection = _oracleConnection.Create();

            const string sql = @"SELECT * FROM BNK_GOOD_UNIT";

            var result = await connection.QueryAsync<SitamUnitType>(sql);

            return result.ToList();
        }

        #endregion

        #region GetAllAssetGroupAsync

        public async Task<List<SitamAssetGroup>> GetAllAssetGroupAsync()
        {
            using var connection = _oracleConnection.Create();

            const string sql = @"SELECT DISTINCT ASSET_GROUP_CODE,ASSET_GROUP FROM BNK_GOOD_TYPE";

            var result = await connection.QueryAsync<SitamAssetGroup>(sql);

            return result.ToList();
        }

        #endregion

        #region GetAllDepreciationGroupAsync

        public async Task<List<SitamDepreciationGroup>> GetAllDepreciationGroupAsync()
        {
            using var connection = _oracleConnection.Create();

            const string sql = @"SELECT DISTINCT DEPRECIATION_GROUP_CODE,DEPRECIATION_GROUP  FROM BNK_GOOD_TYPE";

            var result = await connection.QueryAsync<SitamDepreciationGroup>(sql);

            return result.ToList();
        }

        #endregion
    }
}
