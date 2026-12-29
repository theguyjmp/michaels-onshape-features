
//_______________________________________________________________________________________________________________________________________________
//
// This FeatureScript is owned by Michael Pascoe and is distributed by CADSharp LLC. 
// You may not redistribute it for commercial purposes without the permission of said owner and CADSharp LLC. Copyright (c) 2023 Michael Pascoe.
//_______________________________________________________________________________________________________________________________________________


FeatureScript 1483;
// import(path : "onshape/std/geometry.fs", version : "1483.0");
import(path : "12312312345abcabcabcdeff/f2bb4cfe550d510254d4a301/b9a58548f6cc4fa7acef723a", version : "b083afeff192a28caed2f28c");
APPROX::import(path : "dae90104023793fdfdd6177d/fc4390805b47d171c300612a/ee8dcaf04b4d7845de58e278", version : "b8d64e42e153df062a5d8c08");

// Evan Reese.
DISPLACE::import(path : "9b00821c9e2a178dd430f378/999a8267cfdda763aec99c44/6308ccfbb5228d00e87bac96", version : "7e9f1a1f24832173df2d12c7");

// CADSharp
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");

// Quick pattern function.
import(path : "d7428eb41863d0f768ef41bf/84239564506bc4fb4b02367e/eace04e321a04b5f2894990f", version : "47b65324d6644ce5335b305f");

// Custom library function by Alex Kempen, Thanks Alex!
import(path : "4c21d0c3c89c0a81aadfdac6/636ff98c3710f0d81fcecbf8/3732a1478a38cc5723a9801f", version : "17c016200f841487aca7f892");

// Import texture studios to be used
// Architectural
bargrating::import(path : "b6d9fec658d98a5d08c315a5", version : "695607f006b9ed9a530d8e01");
beadedboard::import(path : "8afbe4e85a6a69d645b3d50d", version : "cd2ca0175ac2c01ef5e2e03d");
brick::import(path : "f6d509eef72a6dd9b771aa53", version : "fc2d2baee76565572ae7d084");
diamondplate::import(path : "ea95ed192b98d11e24e76916", version : "3c67574c81fbae488cbfa8e1");
greekkey::import(path : "047aa5926e601baa91d5745a", version : "27c1fffbec9da5a4cd96ca80");
egganddart::import(path : "682e733007cc717039191f4d", version : "cdff472f8e2fbfccdf6de861");
expandedmetal::import(path : "7839058185388b1efd3408d2", version : "ed219ee5cc40203492f647e0");
panelraised::import(path : "5b2c082cb1afcc1b37f3fccc", version : "a8a1448481b9e29404953cc8");
panelflat::import(path : "ebdfd6b9eeffbb384317c85d", version : "a7369b2eb98627be3e3f6f27");
tile::import(path : "8c548d4c9f9c51b346a3d408", version : "414fcc16bcfd30412331b227");
tongueandgroove::import(path : "c81f13f0893d6b041bd243ee", version : "f23960c37b1412070540f647");
weave::import(path : "2a55c27bcf5ec45848e643f7", version : "bb4a37fffc2330006493e055");
wiremesh::import(path : "4fb825cf7323dc12b25bcb71", version : "129c5b0aa7a672350689b5d1");
woodplankone::import(path : "da4cf4daa4a1a9fabdb318ab", version : "280fdf9f50c7d7beac4a14d9");
woodplanktwo::import(path : "f32d543c3fb90ce02d2c0fe8", version : "023f4b0b800ceafedb2eddfd");
woodplankthree::import(path : "ea0d1a243d9b91cf5a56b599", version : "a60dfcbc1f19728b63545ea7");

// Natural
grass::import(path : "4917159009b6561e5b33fe25", version : "0b0963a9269309036e3f0e98");
stone::import(path : "7e9c5dbfd0191cc54e48cfe2", version : "990511563615ab9ffb340135");

// Shapes
circle::import(path : "d2fb4670a270bf6f5c7be502", version : "0afa9ba607f2cfec70a201ec");
diamond::import(path : "2a45a78998b22ec49a4801d7", version : "6b398c4cfbba0ac9ccf82bdb");
hexagon::import(path : "77930bcf60bd10cc9773b684", version : "a9271a2029f412c709c6f68c");
onshapelogo::import(path : "09861f7f8f2ae257a0d231fb", version : "f45d2c853eecd3821f47dfb8");
pyramid::import(path : "f25e5f1b2bf2a31e0410fe4f", version : "fa1b9f55cf3da3820df46f98");
sphere::import(path : "cf28bb3cd3812586beedb19f", version : "550a6e75b8a34f327417eead");
square::import(path : "84784e5fa04cb6a8a5808ecb", version : "3e9e38df4865564ba69fa402");

// Icons
icon::import(path : "d4fd0753c992246c99fbaf3a", version : "f89aa7f07fd78a14a01d4671");
settings::import(path : "22a4099e80e992da01e4e62d", version : "dbf5c45816cecaf09634d8b6");
editor::import(path : "47ef2ef24df1f9cad9f8295c", version : "4973f8c45108bce3f29d5774");
bargratingicon::import(path : "a29efc5cc2b835b6b2eaa44e", version : "3890050cf52e0cd906ed58bd");
beadedboardicon::import(path : "6b08828b13c3ac8fb40f9862", version : "8cf9f7ca0202d737b85997e4");
brickicon::import(path : "714cf0359c229c0b51cd9cbb", version : "8712a4dc99a57805fecd3ef2");
herringboneicon::import(path : "47419528846b1e4be50c7f15", version : "06c4850e9421829bf60ec211");
diamondplateicon::import(path : "be592fd05cce34a10474cb60", version : "4ac646997757d7869af967fb");
egganddarticon::import(path : "c17fe689067e4a13115fb994", version : "9406ae103b81e7918ef5db72");
expandedmetalicon::import(path : "290aee87515b7180a5a210ce", version : "7c60f147f61fbe7634c1dcc2");
greekkeysicon::import(path : "65788d71f12f238b44baaf78", version : "221bca8e1f5ee309f3f17e0d");
panelraisedicon::import(path : "9075434a4c6dfc1db7e8b546", version : "ec49f1d2db5aeb82228bdb62");
panelflaticon::import(path : "bf73dbb03cef01152af2fcde", version : "835ec5e5e99d39ff5621877c");
tileicon::import(path : "40db6c48652d146312a41f3e", version : "ae19f10c7b9c99ebb2814f43");
tongueandgrooveicon::import(path : "3aa541a519b00f53b1e154ef", version : "5d83b0cd4be19a9a837c052a");
wiremeshicon::import(path : "bfec3586d8622d564d65e782", version : "e2b86c9bd17dc2252943763f");
woodplankoneicon::import(path : "466ddf11819d4bc268129169", version : "1c5a1c44692af2e9068a90f3");
woodplanktwoicon::import(path : "d0159fd54d5ed9321c895261", version : "251165437750b283799cf730");
woodplankthreeicon::import(path : "a300a7d3e8d90e20b35f6b9a", version : "40dac44e001db44fda7fc2cc");
grassicon::import(path : "36dbb40a6c6189f5554558e0", version : "0edf1a66aafafb066fabcebb");
stoneicon::import(path : "c4de6404a0b0fe8682309f1f", version : "5af3bc340417552c083ee9cf");
circleicon::import(path : "4ac2f166d32efd2afaf8c392", version : "02d4eae446f5aa9da53b09bc");
diamondicon::import(path : "55780fae000e31c839e39312", version : "7617fbd035feb3ee41117323");
hexagonicon::import(path : "6ce65528febc1c4906232d04", version : "3ab9f97d8cc4a94bcfdcc2c8");
onshapelogoicon::import(path : "75a081307d7b96ea59752f00", version : "8131199d7d64658209208b28");
pyramidicon::import(path : "b746ae9f3576075e20c79369", version : "2345384512208ba90d439774");
sphereicon::import(path : "5e99dc48fdc1fe78d3592ade", version : "1bc41508118c075e48991455");
squareicon::import(path : "17c042cd3a61b00dfe893119", version : "45fa89f1cb8c924f32fef5de");
gridrectangularicon::import(path : "505835dbebec48424b4ff421", version : "f4239495a7209b014fe2257f");
gridcircularicon::import(path : "cf72738c2e3d009425406319", version : "e6cf91e3dccda777822631c6");
staggereduicon::import(path : "9b96ba30772bd783d8f4909e", version : "28242edf466fa9c8e75d57a3");
staggeredvicon::import(path : "685555b732ac0470ff72cb66", version : "2afe633178bdb75c55435e80");
sunflowerfibonacciicon::import(path : "500de54bb3805ef86dd8db60", version : "27506295b845f453400ff4ca");
chevronicon::import(path : "8cac26614079c9e71e0b42e1", version : "b0c7c01d4e9d3b4d81e86d15");
allicon::import(path : "c870fe1be86a447a4988b483", version : "976cdd6a60459cd4a2ca82c0");
selectiveicon::import(path : "73968862a10228d443de7b28", version : "115cbd92c2c004d87a659aa7");
evencolumnsicon::import(path : "a2741939b0040c314cd92ba0", version : "2df60c8d86b8f300e271cb7a");
oddcolumnsicon::import(path : "562860d09cd6584c4a378ad7", version : "71b3f22172116a2c3f035c05");
evenrowsicon::import(path : "f886d2974dce96e60f4896b8", version : "2be0d2b7ed42b0eb585b5010");
oddrowsicon::import(path : "f3278dfb2943090763bf61a2", version : "66308e307c60e152c56f119b");
moveicon::import(path : "9381d0985558715686abd7e3", version : "e678880c7ed34972953de61c");
mirroricon::import(path : "9d207c25c9ec46cb68385286", version : "378a15dbd718c96281f8ed95");
scaleicon::import(path : "242cf5b4ba37a43c8976a9d2", version : "b23814aea13eb9defe41f581");
othericon::import(path : "9aca3fcf36995f043ebdeadc", version : "cb14de2d3e9c83b6b48b0694");


//_______________________________________________________________________________________________________________________________________________
//
// ENUMS & CONFIGURATION TYPES
//_______________________________________________________________________________________________________________________________________________


export enum BoolOpts
{
    annotation { "Name" : "New" }
    NEW_BODIES,
    annotation { "Name" : "Add" }
    ADD,
    annotation { "Name" : "Subtract" }
    SUBTRACT,
    annotation { "Name" : "Intersect" }
    INTERSECT,
    annotation { "Name" : "Split" }
    SPLIT
}

export enum Texture
{
    annotation { "Name" : "_________(Custom)_________" }
    LABEL_CUSTOM,
    annotation { "Name" : "Custom" }
    CUSTOM,

    annotation { "Name" : "_______(Archectural)_______" }
    LABEL_ARCHITECTURAL,
    annotation { "Name" : "Bar grating", "Icon" : bargratingicon::BLOB_DATA }
    BAR_GRATING,
    annotation { "Name" : "Beaded board", "Icon" : beadedboardicon::BLOB_DATA }
    BEADED_BOARD,
    annotation { "Name" : "Brick", "Icon" : brickicon::BLOB_DATA }
    BRICK,
    annotation { "Name" : "Diamond plate", "Icon" : diamondplateicon::BLOB_DATA }
    DIAMOND_PLATE,
    annotation { "Name" : "Egg & dart", "Icon" : egganddarticon::BLOB_DATA }
    EGG_AND_DART,
    annotation { "Name" : "Expanded metal", "Icon" : expandedmetalicon::BLOB_DATA }
    EXPANDED_METAL,
    annotation { "Name" : "Greek keys", "Icon" : greekkeysicon::BLOB_DATA }
    GREEK_KEYS,
    annotation { "Name" : "Panel (Raised)", "Icon" : panelraisedicon::BLOB_DATA } // Equally spaced panel equation (X-#*T)/(#+1)
    PANEL_RAISED,
    annotation { "Name" : "Panel (Flat)", "Icon" : panelflaticon::BLOB_DATA } // Equally spaced panel equation (X-#*T)/(#+1)
    PANEL_FLAT,
    annotation { "Name" : "Tile", "Icon" : tileicon::BLOB_DATA }
    TILE,
    annotation { "Name" : "Tongue & groove", "Icon" : tongueandgrooveicon::BLOB_DATA }
    TONGUE_AND_GROOVE,
    // annotation { "Name" : "Weave" }
    // WEAVE,
    annotation { "Name" : "Wire mesh", "Icon" : wiremeshicon::BLOB_DATA } // have the wire weave.
    WIRE_MESH,
    annotation { "Name" : "Wood plank (1)", "Icon" : woodplankoneicon::BLOB_DATA }
    WOOD_PLANK_ONE,
    annotation { "Name" : "Wood plank (2)", "Icon" : woodplanktwoicon::BLOB_DATA }
    WOOD_PLANK_TWO,
    annotation { "Name" : "Wood plank (3)", "Icon" : woodplankthreeicon::BLOB_DATA }
    WOOD_PLANK_THREE,

    annotation { "Name" : "_________(Natural)_________" }
    LABEL_NATURAL,
    annotation { "Name" : "Grass", "Icon" : grassicon::BLOB_DATA }
    GRASS,
    annotation { "Name" : "Stone", "Icon" : stoneicon::BLOB_DATA }
    STONE,
    // annotation { "Name" : "Wood grain" }
    // WOOD_GRAIN,


    annotation { "Name" : "_________(Shapes)_________" }
    LABEL_SHAPES,
    annotation { "Name" : "Circle", "Icon" : circleicon::BLOB_DATA }
    CIRCLE,
    annotation { "Name" : "Diamond", "Icon" : diamondicon::BLOB_DATA }
    DIAMOND,
    annotation { "Name" : "Hexagon", "Icon" : hexagonicon::BLOB_DATA }
    HEXAGON,
    annotation { "Name" : "Onshape logo", "Icon" : onshapelogoicon::BLOB_DATA }
    ONSHAPE_LOGO,
    annotation { "Name" : "Pyramid", "Icon" : pyramidicon::BLOB_DATA }
    PYRAMID,
    annotation { "Name" : "Sphere", "Icon" : sphereicon::BLOB_DATA }
    SPHERE,
    annotation { "Name" : "Square", "Icon" : squareicon::BLOB_DATA }
    SQUARE,


    // annotation { "Name" : "_________(Tools)_________" }
    // LABEL_TOOLS,
    // annotation { "Name" : "Hatching" }
    // HATCHING,
}

export enum Pattern
{
    annotation { "Name" : "Grid", "Icon" : gridrectangularicon::BLOB_DATA }
    GRID_RECTANGULAR,
    annotation { "Name" : "Grid (circular)", "Icon" : gridcircularicon::BLOB_DATA }
    GRID_CIRCULAR,
    annotation { "Name" : "Staggered (u)", "Icon" : staggereduicon::BLOB_DATA }
    STAGGERED_U,
    annotation { "Name" : "Staggered (v)", "Icon" : staggeredvicon::BLOB_DATA }
    STAGGERED_V,
    annotation { "Name" : "Herringbone", "Icon" : herringboneicon::BLOB_DATA }
    HERRINGBONE,
    annotation { "Name" : "Sunflower / Fibonacci", "Icon" : sunflowerfibonacciicon::BLOB_DATA }
    SUNFLOWER_FIBONACCI,
    annotation { "Name" : "Chevron", "Icon" : chevronicon::BLOB_DATA }
    CHEVRON
}

export enum ConfigScope
{
    annotation { "Name" : "Apply to all", "Icon" : allicon::BLOB_DATA }
    ALL,
    annotation { "Name" : "Selective", "Icon" : selectiveicon::BLOB_DATA }
    SELECTIVE,
    annotation { "Name" : "Even columns", "Icon" : evencolumnsicon::BLOB_DATA }
    EVEN_COLUMNS,
    annotation { "Name" : "Odd columns", "Icon" : oddcolumnsicon::BLOB_DATA }
    ODD_COLUMNS,
    annotation { "Name" : "Even rows", "Icon" : evenrowsicon::BLOB_DATA }
    EVEN_ROWS,
    annotation { "Name" : "Odd rows", "Icon" : oddrowsicon::BLOB_DATA }
    ODD_ROWS
}

export enum ConfigAction
{
    annotation { "Name" : "Move", "Icon" : moveicon::BLOB_DATA }
    MOVE,
    annotation { "Name" : "Mirror", "Icon" : mirroricon::BLOB_DATA }
    MIRROR,
    annotation { "Name" : "Scale", "Icon" : scaleicon::BLOB_DATA }
    SCALE,
    annotation { "Name" : "Other", "Icon" : othericon::BLOB_DATA }
    OTHER
}

export enum MoveFrom
{
    annotation { "Name" : "From current location" }
    CURRENT_LOCATION,
    annotation { "Name" : "From center" }
    CENTER,
    annotation { "Name" : "From left" }
    LEFT,
    annotation { "Name" : "From right" }
    RIGHT,
    annotation { "Name" : "From top" }
    TOP,
    annotation { "Name" : "From bottom" }
    BOTTOM
}

// Required for Toggle button.
export enum Sort
{
    annotation { "Name" : "One" }
    PLUS_X,
    annotation { "Name" : "Two" }
    PLUS_Y,
    annotation { "Name" : "Three" }
    MINUS_X,
    annotation { "Name" : "Four" }
    MINUS_Y
}

export enum BorderLocation
{
    annotation { "Name" : "All" }
    ALL,
    annotation { "Name" : "Left" }
    LEFT,
    annotation { "Name" : "Right" }
    RIGHT,
    annotation { "Name" : "Top" }
    TOP,
    annotation { "Name" : "Bottom" }
    BOTTOM,
    annotation { "Name" : "Around each part" }
    AROUND_EACH_PART
}

export enum EdgeCondition
{
    annotation { "Name" : "Default edge condition" }
    DEFAULT,
    annotation { "Name" : "Save off surface parts" }
    KEEP_ALL_PARTS,
    annotation { "Name" : "Trim parts at edges" }
    TRIM_AT_EDGES
}

export enum CustomParameterUnits
{
    annotation { "Name" : "Length" }
    LENGTH,
    annotation { "Name" : "Angle" }
    ANGLE,
    annotation { "Name" : "Unitless" }
    NONE
}

export enum DataMode
{
    annotation { "Name" : "Live data" }
    LIVE,
    annotation { "Name" : "Cached data" }
    CACHED
}

export enum MainMenu
{
    annotation { "Name" : "Settings", "Icon" : settings::BLOB_DATA }
    SETTINGS,
    annotation { "Name" : "Editor", "Icon" : editor::BLOB_DATA }
    EDITOR
}

export enum TextureMode
{
    annotation { "Name" : "Pattern", "Icon" : settings::BLOB_DATA }
    PATTERN,
    annotation { "Name" : "Surface", "Icon" : editor::BLOB_DATA }
    SURFACE
}


//_______________________________________________________________________________________________________________________________________________
//
// CONSTANTS & MAPS
//_______________________________________________________________________________________________________________________________________________


// Map of textures to be used for instantiations.
// Variables declared outside the feature scope need to be all caps.
export const TEXTURE_MAP = {
        Texture.BAR_GRATING : bargrating::build,
        Texture.BEADED_BOARD : beadedboard::build,
        Texture.BRICK : brick::build,
        Texture.DIAMOND_PLATE : diamondplate::build,
        Texture.EGG_AND_DART : egganddart::build,
        Texture.EXPANDED_METAL : expandedmetal::build,
        Texture.GREEK_KEYS : greekkey::build,
        Texture.PANEL_RAISED : panelraised::build,
        Texture.PANEL_FLAT : panelflat::build,
        Texture.TILE : tile::build,
        Texture.TONGUE_AND_GROOVE : tongueandgroove::build,
        Texture.WIRE_MESH : wiremesh::build,
        Texture.WOOD_PLANK_ONE : woodplankone::build,
        Texture.WOOD_PLANK_TWO : woodplanktwo::build,
        Texture.WOOD_PLANK_THREE : woodplankthree::build,
        Texture.GRASS : grass::build,
        Texture.STONE : stone::build,
        Texture.CIRCLE : circle::build,
        Texture.DIAMOND : diamond::build,
        Texture.HEXAGON : hexagon::build,
        Texture.ONSHAPE_LOGO : onshapelogo::build,
        Texture.PYRAMID : pyramid::build,
        Texture.SPHERE : sphere::build,
        Texture.SQUARE : square::build };

// 0 * inch will default to auto Z.
export const TEXTURE_SIZE_Z_MAP = {
        Texture.BAR_GRATING : 1.5 * inch,
        Texture.BEADED_BOARD : 0.625 * inch,
        Texture.BRICK : 0 * inch,
        Texture.DIAMOND_PLATE : 0.125 * inch,
        Texture.EGG_AND_DART : 0 * inch,
        Texture.EXPANDED_METAL : 0.125 * inch,
        Texture.GREEK_KEYS : 0.25 * inch,
        Texture.PANEL_RAISED : 0.75 * inch,
        Texture.PANEL_FLAT : 0.75 * inch,
        Texture.TILE : 0.25 * inch,
        Texture.TONGUE_AND_GROOVE : 0.25 * inch,
        Texture.WIRE_MESH : 0 * inch,
        Texture.WOOD_PLANK_ONE : 0.75 * inch,
        Texture.WOOD_PLANK_TWO : 0.75 * inch,
        Texture.WOOD_PLANK_THREE : 0.75 * inch,
        Texture.GRASS : 0 * inch,
        Texture.STONE : 0 * inch,
        Texture.CIRCLE : 0 * inch,
        Texture.DIAMOND : 0 * inch,
        Texture.HEXAGON : 0 * inch,
        Texture.ONSHAPE_LOGO : 0.125 * inch,
        Texture.PYRAMID : 0 * inch,
        Texture.SPHERE : 0 * inch,
        Texture.SQUARE : 0 * inch };

// Bounds for feature parameters.
const ANGLE_BOUNDS = {
            (degree) : [-360, 0, 360]
        } as AngleBoundSpec;

const CUT_DEPTH_BOUNDS = {
            (inch) : [-10000, 0, 10000]
        } as LengthBoundSpec;

const COUNT_BOUNDS = {
            (unitless) : [1, 5, 5000]
        } as IntegerBoundSpec;

const SELECT_COUNT_BOUNDS = {
            (unitless) : [0, 0, 5000]
        } as IntegerBoundSpec;

const OFFSET_BOUNDS = {
            (inch) : [-10000, 0, 10000]
        } as LengthBoundSpec;

const SCALE_BOUND = {
            (inch) : [-10000, .999, 10000] // auto scale: if scale == .999 , then return auto scale size.
        } as LengthBoundSpec;

const cutDepthPlaceholder = 0 * inch;

const gridAnglePlaceholder = 0 * degree;

const POINT_MANIPULATOR = "pointManipulator";
const TRIAD_MANIPULATOR = "triadManipulator";
const NODE_PREFIX = "n";
const CONFIG_PREFIX = "c";


//_______________________________________________________________________________________________________________________________________________
//
// UI PRECONDITION HELPERS
//_______________________________________________________________________________________________________________________________________________


predicate textureMenu(widget is map, prefix is string)
{
    annotation { "Name" : "Name", "UIHint" : UIHint.ALWAYS_HIDDEN }
    widget[prefix ~ "name"] is string;

    annotation { "Name" : "Configuration scope" }
    widget[prefix ~ "scope"] is ConfigScope;

    if (widget[prefix ~ "scope"] == ConfigScope.SELECTIVE)
    {
        annotation { "Name" : "Column" }
        isInteger(widget[prefix ~ "u"], SELECT_COUNT_BOUNDS);

        annotation { "Name" : "Row" }
        isInteger(widget[prefix ~ "v"], SELECT_COUNT_BOUNDS);
    }

    // -------------------------------
    // Config action selector
    // -------------------------------
    annotation { "Name" : "Config action", "UIHint" : "HORIZONTAL_ENUM" }
    widget[prefix ~ "action"] is ConfigAction;

    // ===============================
    // MOVE
    // ===============================
    if (widget[prefix ~ "action"] == ConfigAction.MOVE)
    {
        annotation { "Name" : "Move", "Default" : false }
        widget[prefix ~ "transform"] is boolean;

        if (widget[prefix ~ "transform"])
        {
            // Gate row/column logic.
            annotation { "Name" : "Move", "Default" : false, "UIHint" : UIHint.ALWAYS_HIDDEN }
            widget[prefix ~ "SelectiveRowColumnLogicReturn"] is boolean;

            annotation { "Name" : "Move from" }
            widget[prefix ~ "moveFrom"] is MoveFrom;

            annotation { "Name" : "X translation", "Icon" : Icon.ALONG_X }
            isLength(widget[prefix ~ "dx"], OFFSET_BOUNDS);

            annotation { "Name" : "Y translation", "Icon" : Icon.ALONG_Y }
            isLength(widget[prefix ~ "dy"], OFFSET_BOUNDS);

            annotation { "Name" : "Z translation", "Icon" : Icon.ALONG_Z }
            isLength(widget[prefix ~ "dz"], OFFSET_BOUNDS);

            annotation { "Name" : "Rotate X", "Icon" : Icon.X_ROTATION_LIMIT_MAX }
            isAngle(widget[prefix ~ "rx"], ANGLE_BOUNDS);

            annotation { "Name" : "Rotate Y", "Icon" : Icon.Y_ROTATION_LIMIT_MAX }
            isAngle(widget[prefix ~ "ry"], ANGLE_BOUNDS);

            annotation { "Name" : "Rotate Z", "Icon" : Icon.Z_ROTATION_LIMIT_MAX }
            isAngle(widget[prefix ~ "rz"], ANGLE_BOUNDS);

            annotation { "Name" : "Override u parameter" }
            widget[prefix ~ "overrideUParameter"] is boolean;

            if (widget[prefix ~ "overrideUParameter"])
            {
                annotation { "Name" : "U parameter" }
                isReal(widget[prefix ~ "uParameter"],
                    { (unitless) : [0, 0.5, 1] } as RealBoundSpec);
            }

            annotation { "Name" : "Override v parameter" }
            widget[prefix ~ "overrideVParameter"] is boolean;

            if (widget[prefix ~ "overrideVParameter"])
            {
                annotation { "Name" : "V parameter" }
                isReal(widget[prefix ~ "vParameter"],
                    { (unitless) : [0, 0.5, 1] } as RealBoundSpec);
            }
        }
    }

    // ===============================
    // MIRROR
    // ===============================
    if (widget[prefix ~ "action"] == ConfigAction.MIRROR)
    {
        annotation { "Name" : "Mirror", "Default" : false }
        widget[prefix ~ "mirror"] is boolean;

        if (widget[prefix ~ "mirror"])
        {
            annotation { "Name" : "Mirror X" }
            widget[prefix ~ "mirrorX"] is boolean;

            annotation { "Name" : "Mirror Y" }
            widget[prefix ~ "mirrorY"] is boolean;

            annotation { "Name" : "Mirror Z" }
            widget[prefix ~ "mirrorZ"] is boolean;
        }
    }

    // ===============================
    // SCALE
    // ===============================
    if (widget[prefix ~ "action"] == ConfigAction.SCALE)
    {
        annotation { "Name" : "Scale", "Default" : false }
        widget[prefix ~ "scale"] is boolean;

        if (widget[prefix ~ "scale"])
        {
            annotation { "Name" : "Toggle X Returned",
                        "UIHint" : UIHint.ALWAYS_HIDDEN,
                        "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE,
                        "Default" : Sort.PLUS_X }
            widget[prefix ~ "sortXReturned"] is Sort;

            if (widget[prefix ~ "sortXReturned"] == Sort.PLUS_X)
            {
                annotation { "Name" : "Size X" }
                isLength(widget[prefix ~ "sizeX"], SCALE_BOUND);
            }
            else if (widget[prefix ~ "sortXReturned"] == Sort.PLUS_Y)
            {
                annotation { "Name" : "Size X", "Default" : "         (Auto scale)",
                            "UIHint" : UIHint.READ_ONLY,
                            "UIHint" : UIHint.DISPLAY_SHORT }
                widget[prefix ~ "messageX1"] is string;
            }
            else if (widget[prefix ~ "sortXReturned"] == Sort.MINUS_X)
            {
                annotation { "Name" : "Size X", "Default" : "         (Equals y)",
                            "UIHint" : UIHint.READ_ONLY,
                            "UIHint" : UIHint.DISPLAY_SHORT }
                widget[prefix ~ "messageX2"] is string;
            }
            else if (widget[prefix ~ "sortXReturned"] == Sort.MINUS_Y)
            {
                annotation { "Name" : "Size X", "Default" : "         (Equals z)",
                            "UIHint" : UIHint.READ_ONLY,
                            "UIHint" : UIHint.DISPLAY_SHORT }
                widget[prefix ~ "messageX3"] is string;
            }

            annotation { "Name" : "Toggle X", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE }
            widget[prefix ~ "sortX"] is Sort;

            // --- Y ---
            annotation { "Name" : "Toggle Y Returned",
                        "UIHint" : UIHint.ALWAYS_HIDDEN,
                        "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE,
                        "Default" : Sort.PLUS_X }
            widget[prefix ~ "sortYReturned"] is Sort;

            if (widget[prefix ~ "sortYReturned"] == Sort.PLUS_X)
            {
                annotation { "Name" : "Size Y" }
                isLength(widget[prefix ~ "sizeY"], SCALE_BOUND);
            }
            else if (widget[prefix ~ "sortYReturned"] == Sort.PLUS_Y)
            {
                annotation { "Name" : "Size Y", "Default" : "         (Auto scale)",
                            "UIHint" : UIHint.READ_ONLY,
                            "UIHint" : UIHint.DISPLAY_SHORT }
                widget[prefix ~ "messageY1"] is string;
            }
            else if (widget[prefix ~ "sortYReturned"] == Sort.MINUS_X)
            {
                annotation { "Name" : "Size Y", "Default" : "         (Equals x)",
                            "UIHint" : UIHint.READ_ONLY,
                            "UIHint" : UIHint.DISPLAY_SHORT }
                widget[prefix ~ "messageY2"] is string;
            }
            else if (widget[prefix ~ "sortYReturned"] == Sort.MINUS_Y)
            {
                annotation { "Name" : "Size Y", "Default" : "         (Equals z)",
                            "UIHint" : UIHint.READ_ONLY,
                            "UIHint" : UIHint.DISPLAY_SHORT }
                widget[prefix ~ "messageY3"] is string;
            }

            annotation { "Name" : "Toggle Y", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE }
            widget[prefix ~ "sortY"] is Sort;

            // --- Z ---
            annotation { "Name" : "Toggle Z Returned",
                        "UIHint" : UIHint.ALWAYS_HIDDEN,
                        "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE,
                        "Default" : Sort.PLUS_X }
            widget[prefix ~ "sortZReturned"] is Sort;

            if (widget[prefix ~ "sortZReturned"] == Sort.PLUS_X)
            {
                annotation { "Name" : "Size Z" }
                isLength(widget[prefix ~ "sizeZ"], SCALE_BOUND);
            }
            else if (widget[prefix ~ "sortZReturned"] == Sort.PLUS_Y)
            {
                annotation { "Name" : "Size Z", "Default" : "         (Auto scale)",
                            "UIHint" : UIHint.READ_ONLY,
                            "UIHint" : UIHint.DISPLAY_SHORT }
                widget[prefix ~ "messageZ1"] is string;
            }
            else if (widget[prefix ~ "sortZReturned"] == Sort.MINUS_X)
            {
                annotation { "Name" : "Size Z", "Default" : "         (Equals x)",
                            "UIHint" : UIHint.READ_ONLY,
                            "UIHint" : UIHint.DISPLAY_SHORT }
                widget[prefix ~ "messageZ2"] is string;
            }
            else if (widget[prefix ~ "sortZReturned"] == Sort.MINUS_Y)
            {
                annotation { "Name" : "Size Z", "Default" : "         (Equals y)",
                            "UIHint" : UIHint.READ_ONLY,
                            "UIHint" : UIHint.DISPLAY_SHORT }
                widget[prefix ~ "messageZ3"] is string;
            }

            annotation { "Name" : "Toggle Z", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE }
            widget[prefix ~ "sortZ"] is Sort;
        }
    }

    // ===============================
    // OTHER
    // ===============================
    if (widget[prefix ~ "action"] == ConfigAction.OTHER)
    {
        annotation { "Name" : "Border", "Default" : false }
        widget[prefix ~ "border"] is boolean;

        if (widget[prefix ~ "border"])
        {
            annotation { "Name" : "Edge condition" }
            widget[prefix ~ "edgeCondition"] is EdgeCondition;

            annotation { "Name" : "Border location", "UIHint" : UIHint.SHOW_LABEL }
            widget[prefix ~ "borderLocation"] is BorderLocation;

            annotation { "Name" : "Border offset", "UIHint" : UIHint.SHOW_LABEL }
            isLength(widget[prefix ~ "borderOffset"], OFFSET_BOUNDS);
        }

        annotation { "Name" : "Custom parameter", "Default" : false }
        widget[prefix ~ "customParameter"] is boolean;

        if (widget[prefix ~ "customParameter"])
        {
            annotation { "Name" : "Parameter ID" }
            widget[prefix ~ "customParameterID"] is string;

            annotation { "Name" : "Units" }
            widget[prefix ~ "customParameterUnits"] is CustomParameterUnits;

            if (widget[prefix ~ "customParameterUnits"] == CustomParameterUnits.LENGTH)
            {
                annotation { "Name" : "Custom parameter", "UIHint" : UIHint.SHOW_LABEL }
                isLength(widget[prefix ~ "customParameterLength"], LENGTH_BOUNDS);
            }
            if (widget[prefix ~ "customParameterUnits"] == CustomParameterUnits.ANGLE)
            {
                annotation { "Name" : "Custom parameter", "UIHint" : UIHint.SHOW_LABEL }
                isAngle(widget[prefix ~ "customParameterAngle"], ANGLE_BOUNDS);
            }
            if (widget[prefix ~ "customParameterUnits"] == CustomParameterUnits.NONE)
            {
                annotation { "Name" : "Custom parameter", "UIHint" : UIHint.SHOW_LABEL }
                isInteger(widget[prefix ~ "customParameterInteger"], COUNT_BOUNDS);
            }
        }

        annotation { "Name" : "Delete", "Default" : false }
        widget[prefix ~ "delete"] is boolean;
    }
}

predicate settingsPredicate(definition is map)
{
    annotation { "Name" : "Boolean", "UIHint" : "HORIZONTAL_ENUM" }
    definition.bool is BoolOpts;

    annotation { "Group Name" : "Selection", "Collapsed By Default" : false }
    {
        annotation { "Name" : "Faces to texture", "Filter" : EntityType.FACE, "UIHint" : UIHint.INITIAL_FOCUS }
        definition.Face is Query;

        annotation { "Name" : "Approximate faces", "Default" : true }
        definition.approximateFaces is boolean;

        annotation { "Group Name" : "Merge", "Driving Parameter" : "approximateFaces", "Collapsed By Default" : false }
        {
            if (definition.approximateFaces)
            {
                annotation { "Name" : "Face samples", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                isInteger(definition.faceSamples, { (unitless) : [3, 3, 10000] } as IntegerBoundSpec);

                annotation { "Name" : "Sample border %", "UIHint" : UIHint.REMEMBER_PREVIOUS_VALUE }
                isInteger(definition.sampleBorder, { (unitless) : [0, 20, 100] } as IntegerBoundSpec);
            }
        }

        if (definition.bool != BoolOpts.NEW_BODIES && definition.bool != BoolOpts.SPLIT)
        {
            annotation { "Name" : "Merge scope", "Filter" : EntityType.BODY }
            definition.mergeScope is Query;
        }

        if (definition.bool == BoolOpts.SUBTRACT || definition.bool == BoolOpts.INTERSECT)
        {
            annotation { "Name" : "Keep tools" }
            definition.keepTools is boolean;

            if (definition.bool == BoolOpts.INTERSECT)
            {
                annotation { "Name" : "Keep targets" }
                definition.keepTargets is boolean;
            }
        }
    }

    annotation { "Group Name" : "Texture", "Collapsed By Default" : false }
    {
        annotation { "Name" : "Texture mode", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.textureMode is TextureMode;

        annotation { "Name" : "Texture", "Default" : Texture.BRICK } // , "UIHint" : UIHint.SHOW_LABEL } //, "Icon" : icon::BLOB_DATA }
        definition.texture is Texture;

        annotation { "Name" : "Pattern presets" } // , "UIHint" : UIHint.SHOW_LABEL }
        definition.patternType is Pattern;

        if (definition.texture == Texture.CUSTOM)
        {
            annotation { "Name" : "Same studio", "Default" : false, "UIHint" : UIHint.ALWAYS_HIDDEN }
            definition.sameStudioReturned is boolean;

            if (definition.sameStudioReturned)
            {
                annotation { "Name" : "Select Pattern Part", "Filter" : EntityType.BODY, "MaxNumberOfPicks" : 1 }
                definition.sameStudioBody is Query;

                annotation { "Name" : "Select Mate Connector", "Filter" : BodyType.MATE_CONNECTOR, "MaxNumberOfPicks" : 1 }
                definition.mateConnector is Query;
            }
            else
            {
                annotation { "Name" : "Input body" }
                definition.otherStudioBody is PartStudioData;
            }

            annotation { "Name" : "Same studio", "Default" : false }
            definition.sameStudio is boolean;
        }

        annotation { "Name" : "Column input", "Default" : false, "UIHint" : UIHint.ALWAYS_HIDDEN }
        definition.uInputReturned is boolean;

        if (!definition.uInputReturned)
        {
            annotation { "Name" : "Columns (magenta)" }
            isInteger(definition.uCount, COUNT_BOUNDS);
        }
        else
        {
            annotation { "Name" : "Column width" }
            isLength(definition.uWidth, LENGTH_BOUNDS);
        }

        annotation { "Name" : "Column input", "Default" : false, "UIHint" : UIHint.OPPOSITE_DIRECTION }
        definition.uInput is boolean;

        annotation { "Name" : "Row input", "Default" : false, "UIHint" : UIHint.ALWAYS_HIDDEN }
        definition.vInputReturned is boolean;

        if (!definition.vInputReturned)
        {
            annotation { "Name" : "Rows (cyan)" }
            isInteger(definition.vCount, COUNT_BOUNDS);
        }
        else
        {
            annotation { "Name" : "Row width" }
            isLength(definition.vWidth, LENGTH_BOUNDS);
        }

        annotation { "Name" : "Row input", "Default" : false, "UIHint" : UIHint.OPPOSITE_DIRECTION }
        definition.vInput is boolean;

        annotation { "Name" : "Rotation" }
        isAngle(definition.rotation, ANGLE_BOUNDS);

        annotation { "Name" : "Quick rotate", "UIHint" : UIHint.MATE_CONNECTOR_AXIS_TYPE }
        definition.quickRotate is Sort;
    }

    annotation { "Group Name" : "Performance", "Collapsed By Default" : false }
    {
        annotation { "Name" : "Data mode", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.dataMode is DataMode;

        annotation { "Name" : "Pause regeneration" }
        definition.pauseRegeneration is boolean;

        annotation { "Name" : "Suppress feature" }
        definition.suppressFeature is boolean;
    }
}

predicate editorPredicate(definition is map)
{
    // This hidden number changes the index of the selected point when it's clicked.
    annotation { "Name" : "Node index", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isInteger(definition.nodeIndex, { (unitless) : [0, 0, 1000000] } as IntegerBoundSpec);

    annotation { "Name" : "U node index", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isInteger(definition.uNodeIndex, { (unitless) : [0, 0, 1000000] } as IntegerBoundSpec);

    annotation { "Name" : "V node index", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isInteger(definition.vNodeIndex, { (unitless) : [0, 0, 1000000] } as IntegerBoundSpec);

    annotation { "Name" : "Node data", "Default" : "{}", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isAnything(definition.nodeData);

    annotation { "Name" : "Reset node", "UIHint" : UIHint.DISPLAY_SHORT }
    isButton(definition.resetSelected);

    annotation { "Name" : "Reset all", "UIHint" : UIHint.DISPLAY_SHORT }
    isButton(definition.resetAll);

    annotation { "Name" : "Current node", "Item name" : "Node", "UIHint" : [UIHint.UNCONFIGURABLE],
                "Driven query" : "entities", "Item label template" : "#nname" }
    definition.currentNode is array;
    for (var widget in definition.currentNode)
    {
        annotation { "Name" : "Entities", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1, "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.READ_ONLY] }
        widget.entities is Query;

        textureMenu(widget, NODE_PREFIX);
    }

    annotation { "Name" : "Config history", "Item name" : "Config", "Item label template" : "#cname", "UIHint" : UIHint.COLLAPSE_ARRAY_ITEMS }
    definition.configs is array;
    for (var widget in definition.configs)
    {
        textureMenu(widget, CONFIG_PREFIX);
    }
}



//_______________________________________________________________________________________________________________________________________________
//
// 🔴 FEATURE DEFINITION 🔴
//_______________________________________________________________________________________________________________________________________________


annotation {
        "Feature Type Name" : "Texture",
        "Icon" : icon::BLOB_DATA,
        "Feature Type Description" : "<br> <b>Summary</b> <br> Creates a texture by patterning parts along the selected surface.",
        "Description Image" : cadsharpLogo::BLOB_DATA,
        "Editing Logic Function" : "editLogic",
        "Manipulator Change Function" : "manipulatorFunction" }
export const surfacePattern = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Main menu", "UIHint" : UIHint.HORIZONTAL_ENUM }
        definition.mainMenu is MainMenu;

        if (definition.mainMenu == MainMenu.SETTINGS)
        {
            settingsPredicate(definition);
        }
        else if (definition.mainMenu == MainMenu.EDITOR)
        {
            editorPredicate(definition);
        }

        cadsharpUrlPredicate(definition);
    }
    {
        if (definition.suppressFeature)
            return;

        definition.note = "[" ~ definition.uNodeIndex ~ ", " ~ definition.vNodeIndex ~ "]";

        definition.nodeData = convertMatrixNodeData(definition.nodeData);
        definition = handleFacesAndUVData(context, id, definition);

        const mergedArrays = matrixToArray(definition.nodeData.originMatrix);
        const nodeIndex = getArrayNodeIndexFromUVMatrix(definition.uNodeIndex, definition.vNodeIndex, definition.nodeData.originMatrix);

        const pointManip = pointsManipulator({
                    "points" : mergedArrays,
                    "index" : nodeIndex
                });

        const thisRotationMatrix = definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex].rotationMatrix;
        const thisOffsetVector = vector(
            definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex].dx,
            definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex].dy,
            definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex].dz);

        const triadTransform = thisRotationMatrix == undefined ?
            definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex].transform :
            transform(matrix(thisRotationMatrix), thisOffsetVector);

        const triadManip = fullTriadManipulator({
                    "base" : definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex].base,
                    "transform" : triadTransform,
                    "displayEditView" : true,
                    "sources" : definition.Face
                });

        addManipulators(context, id, { (POINT_MANIPULATOR) : pointManip, (TRIAD_MANIPULATOR) : triadManip });

        if (!isUndefinedOrEmptyString(definition.note))
            reportFeatureInfo(context, id, definition.note);
    });

//_______________________________________________________________________________________________________________________________________________
//
// 🔴 MANIPULATOR FUNCTIONS 🔴
//_______________________________________________________________________________________________________________________________________________

// IMPORTANT: This function is only triggered when the user clicks or drags a manipulator of any kind.
export function manipulatorFunction(context is Context, definition is map, input is map) returns map
{
    // Switch main menu tab to edit mode.
    definition.mainMenu = MainMenu.EDITOR;

    // Capture state before manipulation for delta calculation.
    var oldTriad = definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex];
    var oldDx = oldTriad.dx;
    var oldDy = oldTriad.dy;
    var oldDz = oldTriad.dz;
    var oldRot = oldTriad.rotationMatrix;
    if (oldRot == undefined)
        oldRot = identityMatrix(3);
    var oldEuler = matrixToEuler(matrix(oldRot));

    // 1. Handle Selection Changes (Point Manipulator)
    if (input[POINT_MANIPULATOR] is map)
    {
        const nodeIndex = input[POINT_MANIPULATOR].index;
        const uvNodeArrayIndex = getUVNodeIndexesFromArrayNode(nodeIndex, definition.nodeData.originMatrix);
        definition.uNodeIndex = uvNodeArrayIndex[0];
        definition.vNodeIndex = uvNodeArrayIndex[1];

        // On selection, we want currentNode to reflect the active config for this node?
        // Or the NET position?
        // Existing behavior: currentNode reflects the Config we are editing.
        // We will update currentNode based on the Matching Config later.
    }

    // 2. Handle Drag Changes (Triad Manipulator)
    if (input[TRIAD_MANIPULATOR] is map)
    {
        definition = triadManipulatorHandler(context, definition, input[TRIAD_MANIPULATOR].transform, input[TRIAD_MANIPULATOR].dragType);
    }

    // 3. Calculate Delta (World Space / Net Change)
    var newTriad = definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex];
    var deltaDx = newTriad.dx - oldDx;
    var deltaDy = newTriad.dy - oldDy;
    var deltaDz = newTriad.dz - oldDz;

    var newRot = newTriad.rotationMatrix;
    if (newRot == undefined)
        newRot = identityMatrix(3);
    var newEuler = matrixToEuler(matrix(newRot));
    var deltaRx = newEuler.rx - oldEuler.rx;
    var deltaRy = newEuler.ry - oldEuler.ry;
    var deltaRz = newEuler.rz - oldEuler.rz;

    // 4. Update CurrentNode (representing the ACTIVE CONFIG)
    if (size(definition.currentNode) == 0)
        definition.currentNode = [{}];
    var node = definition.currentNode[0];

    // Ensure Scope is set.
    if (node[NODE_PREFIX ~ "scope"] == undefined)
    {
        node[NODE_PREFIX ~ "scope"] = ConfigScope.SELECTIVE;
        node[NODE_PREFIX ~ "u"] = definition.uNodeIndex;
        node[NODE_PREFIX ~ "v"] = definition.vNodeIndex;
        node[NODE_PREFIX ~ "name"] = getScopeName(ConfigScope.SELECTIVE, definition.uNodeIndex, definition.vNodeIndex);
    }

    // Update Scope Name if selection changed.
    if (input[POINT_MANIPULATOR] is map)
    {
        // IMPORTANT: Save the current node to configs BEFORE switching to new node.
        if (size(definition.currentNode) > 0)
        {
            var oldNode = definition.currentNode[0];
            var oldScope = oldNode[NODE_PREFIX ~ "scope"];
            var oldU = oldNode[NODE_PREFIX ~ "u"];
            var oldV = oldNode[NODE_PREFIX ~ "v"];

            // Save if node has a scope AND (is modified OR has non-default scope)
            // This ensures scope changes alone are saved.
            if (oldScope != undefined && (isNodeModified(oldNode) || oldScope != ConfigScope.SELECTIVE))
            {
                var matchIndex = findMatchingConfig(definition.configs, oldScope, oldU == undefined ? 0 : oldU, oldV == undefined ? 0 : oldV);
                if (matchIndex != -1)
                {
                    // Update existing config.
                    definition.configs[matchIndex] = syncNodeToConfig(oldNode, definition.configs[matchIndex]);
                }
                else
                {
                    // Create new config (happens when scope was changed)
                    var newConf = syncNodeToConfig(oldNode, {});
                    definition.configs = append(definition.configs, newConf);
                }
            }
        }

        // Now load the newly selected node
        // Now load the newly selected node
        // Simplified Logic: Stick to what the user clicked.
        var foundScope = ConfigScope.SELECTIVE;
        var foundU = definition.uNodeIndex;
        var foundV = definition.vNodeIndex;

        node[NODE_PREFIX ~ "scope"] = foundScope;
        node[NODE_PREFIX ~ "u"] = foundU;
        node[NODE_PREFIX ~ "v"] = foundV;
        node[NODE_PREFIX ~ "name"] = getScopeName(foundScope, foundU, foundV);

        // Load values from matching SELECTIVE config (or 0 if none)
        // This findMatchingConfig only looks for EXACT matching scope/u/v.
        var matchIndex = findMatchingConfig(definition.configs, foundScope, foundU, foundV);
        if (matchIndex != -1)
        {
            node = syncConfigToNode(definition.configs[matchIndex], node);
        }
        else
        {
            node = resetNodeToZero(node);
        }
    }
    else if (input[TRIAD_MANIPULATOR] is map)
    {
        // Safety: Ensure node matches current config state before applying delta.
        var matchIndex = findMatchingConfig(definition.configs, node[NODE_PREFIX ~ "scope"], definition.uNodeIndex, definition.vNodeIndex);
        if (matchIndex != -1)
        {
            node = syncConfigToNode(definition.configs[matchIndex], node);
        }

        // Apply Delta to Config-Values in currentNode.
        if (node[NODE_PREFIX ~ "dx"] == undefined)
            node[NODE_PREFIX ~ "dx"] = 0 * inch;
        if (node[NODE_PREFIX ~ "dy"] == undefined)
            node[NODE_PREFIX ~ "dy"] = 0 * inch;
        if (node[NODE_PREFIX ~ "dz"] == undefined)
            node[NODE_PREFIX ~ "dz"] = 0 * inch;
        if (node[NODE_PREFIX ~ "rx"] == undefined)
            node[NODE_PREFIX ~ "rx"] = 0 * degree;
        if (node[NODE_PREFIX ~ "ry"] == undefined)
            node[NODE_PREFIX ~ "ry"] = 0 * degree;
        if (node[NODE_PREFIX ~ "rz"] == undefined)
            node[NODE_PREFIX ~ "rz"] = 0 * degree;

        node[NODE_PREFIX ~ "dx"] += deltaDx;
        node[NODE_PREFIX ~ "dy"] += deltaDy;
        node[NODE_PREFIX ~ "dz"] += deltaDz;
        node[NODE_PREFIX ~ "rx"] += deltaRx;
        node[NODE_PREFIX ~ "ry"] += deltaRy;
        node[NODE_PREFIX ~ "rz"] += deltaRz;

        // 5. Sync CurrentNode -> Configs
        matchIndex = findMatchingConfig(definition.configs, node[NODE_PREFIX ~ "scope"], definition.uNodeIndex, definition.vNodeIndex);
        if (matchIndex != -1)
        {
            definition.configs[matchIndex] = syncNodeToConfig(node, definition.configs[matchIndex]);
        }
        else
        {
            var newConf = {};
            newConf = syncNodeToConfig(node, newConf);
            definition.configs = append(definition.configs, newConf);
        }

        // 6. Rebuild NodeData (Visual Feedback for ALL nodes)
        definition = applyConfigsToNodeData(definition);
    }

    definition.currentNode = [node];
    return definition;
}

function isLinearDrag(dragType is ManipulatorDragTypeEnum)
{
    return dragType == ManipulatorDragTypeEnum.LINEAR_X || dragType == ManipulatorDragTypeEnum.LINEAR_Y || dragType == ManipulatorDragTypeEnum.LINEAR_Z;
}

function triadManipulatorHandler(context is Context, definition is map, triadTransform is Transform, dragType is ManipulatorDragTypeEnum) returns map
{
    var triadMap = definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex];
    const transposedLinear = transpose(triadTransform.linear);

    // Convert World Transform to Local Transform relative to Base.
    var baseCS = triadMap.base;
    if (baseCS is CoordSystem)
    {
        var baseTransform = toWorld(baseCS);
        var localTransform = inverse(baseTransform) * triadTransform;

        triadMap.rotationMatrix = localTransform.linear; // Use local rotation?
        // Note: original code used 'transposedLinear' of triadTransform which is weird if triadTransform is World.
        // If we want local rotation, we should use localTransform.linear.
        // But let's stick to translation fix first.
        // Actually, if we are in local space, rotation should also be local.

        triadMap.dx = localTransform.translation[0];
        triadMap.dy = localTransform.translation[1];
        triadMap.dz = localTransform.translation[2];

        // Update rotation if needed (assuming Euler extraction expects local matrix)
        if (localTransform.linear != undefined)
        {
            triadMap.rotationMatrix = localTransform.linear;
        }
    }
    else
    {
        // Fallback if base is missing? Should shouldn't happen.
        triadMap.rotationMatrix = triadTransform.linear;
        triadMap.dx = triadTransform.translation[0];
        triadMap.dy = triadTransform.translation[1];
        triadMap.dz = triadTransform.translation[2];
    }

    const coord = triadMap.base as CoordSystem;
    // const newVertex = toWorld(triadMap.base as CoordSystem, vector(triadMap.dx, triadMap.dy, triadMap.dz));
    addDebugPoint(context, WORLD_ORIGIN, DebugColor.CYAN);

    definition.nodeData.triadMapMatrix[definition.uNodeIndex][definition.vNodeIndex] = triadMap;

    return definition;
}

export function findMatchingConfig(configs is array, scope is ConfigScope, u is number, v is number) returns number
{
    for (var i = 0; i < size(configs); i += 1)
    {
        var conf = configs[i];
        if (conf[CONFIG_PREFIX ~ "scope"] == scope)
        {
            if (scope == ConfigScope.SELECTIVE)
            {
                if (conf[CONFIG_PREFIX ~ "u"] == u && conf[CONFIG_PREFIX ~ "v"] == v)
                    return i;
            }
            else
            {
                return i;
            }
        }
    }
    return -1;
}

export function syncNodeToConfig(node is map, config is map) returns map
{
    // Move
    config[CONFIG_PREFIX ~ "dx"] = node[NODE_PREFIX ~ "dx"];
    config[CONFIG_PREFIX ~ "dy"] = node[NODE_PREFIX ~ "dy"];
    config[CONFIG_PREFIX ~ "dz"] = node[NODE_PREFIX ~ "dz"];
    config[CONFIG_PREFIX ~ "rx"] = node[NODE_PREFIX ~ "rx"];
    config[CONFIG_PREFIX ~ "ry"] = node[NODE_PREFIX ~ "ry"];
    config[CONFIG_PREFIX ~ "rz"] = node[NODE_PREFIX ~ "rz"];

    // Mirror
    config[CONFIG_PREFIX ~ "mirror"] = node[NODE_PREFIX ~ "mirror"];
    config[CONFIG_PREFIX ~ "mirrorX"] = node[NODE_PREFIX ~ "mirrorX"];
    config[CONFIG_PREFIX ~ "mirrorY"] = node[NODE_PREFIX ~ "mirrorY"];
    config[CONFIG_PREFIX ~ "mirrorZ"] = node[NODE_PREFIX ~ "mirrorZ"];

    // Scale
    config[CONFIG_PREFIX ~ "scale"] = node[NODE_PREFIX ~ "scale"];
    config[CONFIG_PREFIX ~ "sortXReturned"] = node[NODE_PREFIX ~ "sortXReturned"];
    config[CONFIG_PREFIX ~ "sizeX"] = node[NODE_PREFIX ~ "sizeX"];
    config[CONFIG_PREFIX ~ "sortX"] = node[NODE_PREFIX ~ "sortX"];
    config[CONFIG_PREFIX ~ "sortYReturned"] = node[NODE_PREFIX ~ "sortYReturned"];
    config[CONFIG_PREFIX ~ "sizeY"] = node[NODE_PREFIX ~ "sizeY"];
    config[CONFIG_PREFIX ~ "sortY"] = node[NODE_PREFIX ~ "sortY"];
    config[CONFIG_PREFIX ~ "sortZReturned"] = node[NODE_PREFIX ~ "sortZReturned"];
    config[CONFIG_PREFIX ~ "sizeZ"] = node[NODE_PREFIX ~ "sizeZ"];
    config[CONFIG_PREFIX ~ "sortZ"] = node[NODE_PREFIX ~ "sortZ"];

    // Other (Border, Custom, Delete)
    config[CONFIG_PREFIX ~ "border"] = node[NODE_PREFIX ~ "border"];
    config[CONFIG_PREFIX ~ "edgeCondition"] = node[NODE_PREFIX ~ "edgeCondition"];
    config[CONFIG_PREFIX ~ "borderLocation"] = node[NODE_PREFIX ~ "borderLocation"];
    config[CONFIG_PREFIX ~ "borderOffset"] = node[NODE_PREFIX ~ "borderOffset"];

    config[CONFIG_PREFIX ~ "customParameter"] = node[NODE_PREFIX ~ "customParameter"];
    config[CONFIG_PREFIX ~ "customParameterID"] = node[NODE_PREFIX ~ "customParameterID"];
    config[CONFIG_PREFIX ~ "customParameterUnits"] = node[NODE_PREFIX ~ "customParameterUnits"];
    config[CONFIG_PREFIX ~ "customParameterLength"] = node[NODE_PREFIX ~ "customParameterLength"];
    config[CONFIG_PREFIX ~ "customParameterAngle"] = node[NODE_PREFIX ~ "customParameterAngle"];
    config[CONFIG_PREFIX ~ "customParameterInteger"] = node[NODE_PREFIX ~ "customParameterInteger"];

    config[CONFIG_PREFIX ~ "delete"] = node[NODE_PREFIX ~ "delete"];

    if (config[CONFIG_PREFIX ~ "scope"] == undefined)
    {
        config[CONFIG_PREFIX ~ "scope"] = node[NODE_PREFIX ~ "scope"];
        config[CONFIG_PREFIX ~ "u"] = node[NODE_PREFIX ~ "u"];
        config[CONFIG_PREFIX ~ "v"] = node[NODE_PREFIX ~ "v"];
        config[CONFIG_PREFIX ~ "name"] = node[NODE_PREFIX ~ "name"];
        config[CONFIG_PREFIX ~ "action"] = ConfigAction.MOVE;
        config[CONFIG_PREFIX ~ "transform"] = true;
        config[CONFIG_PREFIX ~ "moveFrom"] = MoveFrom.CENTER;
    }
    // Force transform to true if we are syncing move data (and it's not 0? No, let's keep it simple)
    // Actually, we should probably only set transform=true if there is a transform.
    // But for now, let's stick to existing pattern but ensure we don't break "action" selection logic.
    // The user UI sets "action".

    return config;
}

export function syncConfigToNode(config is map, node is map) returns map
{
    // Move
    node[NODE_PREFIX ~ "dx"] = config[CONFIG_PREFIX ~ "dx"];
    node[NODE_PREFIX ~ "dy"] = config[CONFIG_PREFIX ~ "dy"];
    node[NODE_PREFIX ~ "dz"] = config[CONFIG_PREFIX ~ "dz"];
    node[NODE_PREFIX ~ "rx"] = config[CONFIG_PREFIX ~ "rx"];
    node[NODE_PREFIX ~ "ry"] = config[CONFIG_PREFIX ~ "ry"];
    node[NODE_PREFIX ~ "rz"] = config[CONFIG_PREFIX ~ "rz"];
    node[NODE_PREFIX ~ "transform"] = true; // Always enable transform UI block if loaded?

    // Mirror
    node[NODE_PREFIX ~ "mirror"] = config[CONFIG_PREFIX ~ "mirror"];
    node[NODE_PREFIX ~ "mirrorX"] = config[CONFIG_PREFIX ~ "mirrorX"];
    node[NODE_PREFIX ~ "mirrorY"] = config[CONFIG_PREFIX ~ "mirrorY"];
    node[NODE_PREFIX ~ "mirrorZ"] = config[CONFIG_PREFIX ~ "mirrorZ"];

    // Scale
    node[NODE_PREFIX ~ "scale"] = config[CONFIG_PREFIX ~ "scale"];
    node[NODE_PREFIX ~ "sortXReturned"] = config[CONFIG_PREFIX ~ "sortXReturned"];
    node[NODE_PREFIX ~ "sizeX"] = config[CONFIG_PREFIX ~ "sizeX"];
    node[NODE_PREFIX ~ "sortX"] = config[CONFIG_PREFIX ~ "sortX"];
    node[NODE_PREFIX ~ "sortYReturned"] = config[CONFIG_PREFIX ~ "sortYReturned"];
    node[NODE_PREFIX ~ "sizeY"] = config[CONFIG_PREFIX ~ "sizeY"];
    node[NODE_PREFIX ~ "sortY"] = config[CONFIG_PREFIX ~ "sortY"];
    node[NODE_PREFIX ~ "sortZReturned"] = config[CONFIG_PREFIX ~ "sortZReturned"];
    node[NODE_PREFIX ~ "sizeZ"] = config[CONFIG_PREFIX ~ "sizeZ"];
    node[NODE_PREFIX ~ "sortZ"] = config[CONFIG_PREFIX ~ "sortZ"];

    // Other
    node[NODE_PREFIX ~ "border"] = config[CONFIG_PREFIX ~ "border"];
    node[NODE_PREFIX ~ "edgeCondition"] = config[CONFIG_PREFIX ~ "edgeCondition"];
    node[NODE_PREFIX ~ "borderLocation"] = config[CONFIG_PREFIX ~ "borderLocation"];
    node[NODE_PREFIX ~ "borderOffset"] = config[CONFIG_PREFIX ~ "borderOffset"];

    node[NODE_PREFIX ~ "customParameter"] = config[CONFIG_PREFIX ~ "customParameter"];
    node[NODE_PREFIX ~ "customParameterID"] = config[CONFIG_PREFIX ~ "customParameterID"];
    node[NODE_PREFIX ~ "customParameterUnits"] = config[CONFIG_PREFIX ~ "customParameterUnits"];
    node[NODE_PREFIX ~ "customParameterLength"] = config[CONFIG_PREFIX ~ "customParameterLength"];
    node[NODE_PREFIX ~ "customParameterAngle"] = config[CONFIG_PREFIX ~ "customParameterAngle"];
    node[NODE_PREFIX ~ "customParameterInteger"] = config[CONFIG_PREFIX ~ "customParameterInteger"];

    node[NODE_PREFIX ~ "delete"] = config[CONFIG_PREFIX ~ "delete"];

    return node;
}

/**
 * Determines if a configuration should apply to a specific node based on scope rules.
 */
export function shouldApplyConfigToNode(scope is ConfigScope, confU is number, confV is number, nodeU is number, nodeV is number) returns boolean
{
    if (scope == ConfigScope.ALL)
        return true;
    else if (scope == ConfigScope.SELECTIVE)
    {
        if (confU == nodeU && confV == nodeV)
            return true;
            // Corner Master (0,0) -> Apply to ALL
        else if (confU == 0 && confV == 0)
            return true;
            // Row Master (0, v) -> Apply to entire Row v
        else if (confU == 0 && confV == nodeV)
            return true;
            // Column Master (u, 0) -> Apply to entire Column u
        else if (confV == 0 && confU == nodeU)
            return true;
    }
    else if (scope == ConfigScope.EVEN_COLUMNS && isEven(nodeU) && nodeU != 0)
        return true;
    else if (scope == ConfigScope.ODD_COLUMNS && !isEven(nodeU) && nodeU != 0)
        return true;
    else if (scope == ConfigScope.EVEN_ROWS && isEven(nodeV) && nodeV != 0)
        return true;
    else if (scope == ConfigScope.ODD_ROWS && !isEven(nodeV) && nodeV != 0)
        return true;

    return false;
}

/**
 * Restores fields that are undefined in newConfig from oldConfig.
 * This prevents data loss when UI fields are hidden (e.g., switching from Move to Mirror action).
 */
export function restoreHiddenConfigFields(oldConfigs is array, newConfigs is array) returns array
{
    if (size(oldConfigs) != size(newConfigs))
        return newConfigs;

    var restored = [];
    for (var i = 0; i < size(newConfigs); i += 1)
    {
        var oldConf = oldConfigs[i];
        var newConf = newConfigs[i];

        if (oldConf != undefined && newConf != undefined)
        {
            for (var key in oldConf)
            {
                if (newConf[key] == undefined)
                    newConf[key] = oldConf[key];
            }
        }
        restored = append(restored, newConf);
    }
    return restored;
}

export function applyConfigsToNodeData(definition is map) returns map
{
    if (definition.nodeData.triadMapMatrix == undefined)
        return definition;

    var uQty = size(definition.nodeData.triadMapMatrix);
    var vQty = size(definition.nodeData.triadMapMatrix[0]);

    // 1. Reset all nodes to base state (0,0,0)
    for (var u = 0; u < uQty; u += 1)
    {
        for (var v = 0; v < vQty; v += 1)
        {
            var existing = definition.nodeData.triadMapMatrix[u][v];
            existing.dx = 0 * inch;
            existing.dy = 0 * inch;
            existing.dz = 0 * inch;
            existing.rotationMatrix = identityMatrix(3);
            definition.nodeData.triadMapMatrix[u][v] = existing;
        }
    }

    // 2. Apply Configs Additively.
    for (var conf in definition.configs)
    {
        var dx = conf[CONFIG_PREFIX ~ "dx"];
        var dy = conf[CONFIG_PREFIX ~ "dy"];
        var dz = conf[CONFIG_PREFIX ~ "dz"];
        var rx = conf[CONFIG_PREFIX ~ "rx"];
        var ry = conf[CONFIG_PREFIX ~ "ry"];
        var rz = conf[CONFIG_PREFIX ~ "rz"];

        // Only apply if values are defined (may be undefined when Action != MOVE)
        if (dx != undefined && dy != undefined && dz != undefined)
        {
            var rot = eulerToRotationMatrix(rx == undefined ? 0 * degree : rx,
            ry == undefined ? 0 * degree : ry,
            rz == undefined ? 0 * degree : rz);

            var scope = conf[CONFIG_PREFIX ~ "scope"];

            for (var u = 0; u < uQty; u += 1)
            {
                var rowVQty = size(definition.nodeData.triadMapMatrix[u]);
                for (var v = 0; v < rowVQty; v += 1)
                {
                    if (shouldApplyConfigToNode(scope, conf[CONFIG_PREFIX ~ "u"], conf[CONFIG_PREFIX ~ "v"], u, v))
                    {
                        var node = definition.nodeData.triadMapMatrix[u][v];
                        node.dx += dx;
                        node.dy += dy;
                        node.dz += dz;
                        node.rotationMatrix = matrix(node.rotationMatrix) * matrix(rot);
                        definition.nodeData.triadMapMatrix[u][v] = node;
                    }
                }
            }
        }
    }
    return definition;
}

function getScopeName(scope is ConfigScope, u is number, v is number) returns string
{
    if (scope == ConfigScope.ALL)
        return "Apply to all";
    else if (scope == ConfigScope.SELECTIVE)
        return "Selected [" ~ u ~ ", " ~ v ~ "]";
    else if (scope == ConfigScope.EVEN_COLUMNS)
        return "Even columns";
    else if (scope == ConfigScope.ODD_COLUMNS)
        return "Odd columns";
    else if (scope == ConfigScope.EVEN_ROWS)
        return "Even rows";
    else if (scope == ConfigScope.ODD_ROWS) // ODD_ROWS
        return "Odd rows";

    return "Configuration";
}

function updateConfigFromDelta(definition is map, scope is ConfigScope, u is number, v is number, delta is map) returns map
{
    var found = false;
    var configs = definition.configs;
    var qty = size(configs);

    var matchIndex = -1;

    for (var i = 0; i < qty; i += 1)
    {
        var conf = configs[i];
        var cscope = conf[CONFIG_PREFIX ~ "scope"];

        var isMatch = false;
        if (scope == cscope)
        {
            if (scope == ConfigScope.SELECTIVE)
            {
                if (conf[CONFIG_PREFIX ~ "u"] == u && conf[CONFIG_PREFIX ~ "v"] == v)
                    isMatch = true;
            }
            else
            {
                isMatch = true;
            }
        }

        if (isMatch)
        {
            matchIndex = i;
        }
    }

    if (matchIndex != -1)
    {
        // Update Existing.
        var conf = configs[matchIndex];

        // Accumulate Translation.
        conf[CONFIG_PREFIX ~ "dx"] += delta.dx;
        conf[CONFIG_PREFIX ~ "dy"] += delta.dy;
        conf[CONFIG_PREFIX ~ "dz"] += delta.dz;

        // Accumulate Rotation (FIXED: Use Euler deltas like position)
        if (delta.rx != undefined && delta.ry != undefined && delta.rz != undefined)
        {
            conf[CONFIG_PREFIX ~ "rx"] += delta.rx;
            conf[CONFIG_PREFIX ~ "ry"] += delta.ry;
            conf[CONFIG_PREFIX ~ "rz"] += delta.rz;
        }

        definition.configs[matchIndex] = conf;
    }
    else
    {
        // Create New.
        var newConf = {
            (CONFIG_PREFIX ~ "name") : getScopeName(scope, u, v),
            (CONFIG_PREFIX ~ "scope") : scope,
            (CONFIG_PREFIX ~ "u") : u,
            (CONFIG_PREFIX ~ "v") : v,
            (CONFIG_PREFIX ~ "action") : ConfigAction.MOVE,
            (CONFIG_PREFIX ~ "transform") : true,
            (CONFIG_PREFIX ~ "dx") : delta.dx,
            (CONFIG_PREFIX ~ "dy") : delta.dy,
            (CONFIG_PREFIX ~ "dz") : delta.dz,
            (CONFIG_PREFIX ~ "rx") : 0 * degree,
            (CONFIG_PREFIX ~ "ry") : 0 * degree,
            (CONFIG_PREFIX ~ "rz") : 0 * degree,
            (CONFIG_PREFIX ~ "moveFrom") : MoveFrom.CENTER,
            (CONFIG_PREFIX ~ "mirror") : false,
            (CONFIG_PREFIX ~ "scale") : false
        };

        // Apply rotation deltas (FIXED: Use Euler deltas)
        if (delta.rx != undefined && delta.ry != undefined && delta.rz != undefined)
        {
            newConf[(CONFIG_PREFIX ~ "rx")] = delta.rx;
            newConf[(CONFIG_PREFIX ~ "ry")] = delta.ry;
            newConf[(CONFIG_PREFIX ~ "rz")] = delta.rz;
        }

        definition.configs = append(definition.configs, newConf);
    }

    return definition;
}

function computeNodeFromConfigs(definition is map, u is number, v is number) returns map
{
    var totalDx = 0 * inch;
    var totalDy = 0 * inch;
    var totalDz = 0 * inch;
    var totalRot = identityMatrix(3);

    var configs = definition.configs;
    for (var conf in configs)
    {
        if (conf[CONFIG_PREFIX ~ "transform"] && conf[CONFIG_PREFIX ~ "action"] == ConfigAction.MOVE)
        {
            var dx = conf[CONFIG_PREFIX ~ "dx"];
            var dy = conf[CONFIG_PREFIX ~ "dy"];
            var dz = conf[CONFIG_PREFIX ~ "dz"];

            var rx = conf[CONFIG_PREFIX ~ "rx"];
            var ry = conf[CONFIG_PREFIX ~ "ry"];
            var rz = conf[CONFIG_PREFIX ~ "rz"];
            var rot = eulerToRotationMatrix(rx, ry, rz);

            var scope = conf[CONFIG_PREFIX ~ "scope"];
            var apply = false;

            if (scope == ConfigScope.ALL)
                apply = true;
            else if (scope == ConfigScope.SELECTIVE && conf[CONFIG_PREFIX ~ "u"] == u && conf[CONFIG_PREFIX ~ "v"] == v)
                apply = true;
            else if (scope == ConfigScope.EVEN_COLUMNS && isEven(u) && u != 0)
                apply = true;
            else if (scope == ConfigScope.ODD_COLUMNS && !isEven(u) && u != 0)
                apply = true;
            else if (scope == ConfigScope.EVEN_ROWS && isEven(v) && v != 0)
                apply = true;
            else if (scope == ConfigScope.ODD_ROWS && !isEven(v) && v != 0)
                apply = true;

            if (apply)
            {
                totalDx += dx;
                totalDy += dy;
                totalDz += dz;
                totalRot = matrix(totalRot) * matrix(rot);
            }
        }
    }

    return {
            "dx" : totalDx,
            "dy" : totalDy,
            "dz" : totalDz,
            "rotationMatrix" : totalRot
        };
}


//_______________________________________________________________________________________________________________________________________________
//
// 🔴 EDIT LOGIC 🔴
//_______________________________________________________________________________________________________________________________________________

// IMPORTANT: This function is only triggered by user inputs directly into the UI
// Returns values back to input boxes for user.
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map, clickedButton is string) returns map
{
    definition = cadsharpUrlFunctionForPreExistingEditLogic(oldDefinition, definition);
    var needsRecalc = false;

    // Pattern-specific adjustments.
    if (definition.patternType == Pattern.GRID_RECTANGULAR)
    {

    }
    else if (definition.patternType == Pattern.GRID_CIRCULAR)
    {

    }
    else if (definition.patternType == Pattern.STAGGERED_U)
    {

    }
    else if (definition.patternType == Pattern.STAGGERED_V)
    {

    }
    else if (definition.patternType == Pattern.SUNFLOWER_FIBONACCI)
    {

    }
    else if (definition.patternType == Pattern.CHEVRON)
    {

    }


    if (clickedButton == "resetSelected")
    {
        definition = handleResetSelectedButton(definition);
    }

    if (clickedButton == "resetAll")
    {
        definition = handleResetAllButton(definition);
        needsRecalc = true;
    }

    // Ensure user can't change the node preview object unless via through manipulator node selection.
    if (oldDefinition.currentNode != undefined && size(definition.currentNode) != size(oldDefinition.currentNode) && size(definition.currentNode) != 1)
    {
        definition.currentNode = [oldDefinition.currentNode[0]];
    }

    // Sync UI changes from CurrentNode to Configs.
    definition = syncCurrentNodeToConfigs(oldDefinition, definition);

    // Rebuild NodeData from Configs.
    definition = applyConfigsToNodeData(definition);

    // Sync Configs back to CurrentNode (if Configs were edited)
    definition = syncConfigsToCurrentNode(definition);

    /* if (rotChanged)
       {
       // FIXED: Use Euler deltas (matching position and manipulator logic)
       var oldEuler = matrixToEuler(triadMap.rotationMatrix == undefined ? identityMatrix(3) : matrix(triadMap.rotationMatrix));
       delta.rx = newRx - oldEuler.rx;
       delta.ry = newRy - oldEuler.ry;
       delta.rz = newRz - oldEuler.rz;
       }

       definition = updateConfigFromDelta(definition, scope, definition.uNodeIndex, definition.vNodeIndex, delta);
       needsRecalc = true; */



    if (definition.currentNode != oldDefinition.currentNode)
    {
        println("Current Node Array Changed *****************");
    }

    if (definition.configs != oldDefinition.configs)
    {
        println("Configs Array Changed ===========");
    }

    // debug(context, size(definition.currentNode), DebugColor.RED);

    // Handle Regeneration
    // Handle Regeneration.
    if (oldDefinition.Face != definition.Face || oldDefinition.uWidth != definition.uWidth || oldDefinition.vWidth != definition.vWidth || oldDefinition.uCount != definition.uCount || oldDefinition.vCount != definition.vCount || oldDefinition.uInput != definition.uInput || oldDefinition.vInput != definition.vInput || oldDefinition.rotation != definition.rotation || needsRecalc)
    {
        definition = handleRegeneration(context, id, oldDefinition, definition);
    }

    // Quick rotate button.
    if (oldDefinition.quickRotate != definition.quickRotate)
    {
        definition = handleQuickRotate(definition);
    }

    // Handle texture label defaults.
    if (oldDefinition.texture != definition.texture)
    {
        definition = handleTextureLabels(definition);
    }

    // Update UI-returned values.
    definition.sameStudioReturned = definition.sameStudio;
    definition.uInputReturned = definition.uInput;
    definition.vInputReturned = definition.vInput;

    // Update config names.
    if (size(definition.configs) != 0)
    {
        definition = updateConfigNames(definition);

        // Auto-switch active node when config is edited directly in UI array
        // Only switch if: 1) Array size changed (new config added), OR 2) Scope changed in configs array UI
        // Do NOT switch if change came from currentNode sync (which happens on node selection)
        var shouldAutoSwitch = false;
        var targetConfigIndex = -1;

        // Check if array size changed (new config added or removed)
        if (size(oldDefinition.configs) != size(definition.configs))
        {
            shouldAutoSwitch = true;
            targetConfigIndex = size(definition.configs) - 1; // Target the new config.
        }
        // Check if a scope was edited directly in the configs array UI.
        else if (size(oldDefinition.configs) > 0 && size(definition.configs) > 0)
        {
            for (var g = 0; g < size(definition.configs); g += 1)
            {
                // Scope changed in configs array.
                if (oldDefinition.configs[g][CONFIG_PREFIX ~ "scope"] != definition.configs[g][CONFIG_PREFIX ~ "scope"])
                {
                    // Make sure this wasn't from handleScopeChange (currentNode sync)
                    // If currentNode also changed, this was from user selecting different node
                    if (definition.currentNode == oldDefinition.currentNode)
                    {
                        shouldAutoSwitch = true;
                        targetConfigIndex = g;
                        break;
                    }
                }
            }
        }

        if (shouldAutoSwitch && targetConfigIndex != -1)
        {
            // Switch to a node that belongs to this config's scope.
            var targetConfig = definition.configs[targetConfigIndex];
            var targetScope = targetConfig[CONFIG_PREFIX ~ "scope"];
            var confU = targetConfig[CONFIG_PREFIX ~ "u"];
            var confV = targetConfig[CONFIG_PREFIX ~ "v"];

            var nodeCoords = findNodeForScope(targetScope, confU == undefined ? 0 : confU, confV == undefined ? 0 : confV, definition.uCount, definition.vCount);
            definition.uNodeIndex = nodeCoords[0];
            definition.vNodeIndex = nodeCoords[1];

            // Update currentNode to match this scope.
            if (size(definition.currentNode) > 0)
            {
                var node = definition.currentNode[0];
                node[NODE_PREFIX ~ "scope"] = targetScope;
                node[NODE_PREFIX ~ "u"] = definition.uNodeIndex;
                node[NODE_PREFIX ~ "v"] = definition.vNodeIndex;
                node[NODE_PREFIX ~ "name"] = getScopeName(targetScope, definition.uNodeIndex, definition.vNodeIndex);
                node = syncConfigToNode(targetConfig, node);
                definition.currentNode = [node];
            }
        }

        definition = processConfigArray(context, id, oldDefinition, definition);
    }

    // Handle merge scope for boolean operations.
    if (definition.bool != BoolOpts.NEW_BODIES)
    {
        if (size(evaluateQuery(context, oldDefinition.mergeScope)) == 0 || oldDefinition.Face != definition.Face)
        {
            definition.mergeScope = qOwnerBody(definition.Face);
        }
    }

    return definition;
}

/**
 * Constructs a configuration map template. Delete everything but the autofilled map after insertion.
 *
 * @param context {Context} : The current FeatureScript context.
 * @param config {{
 *     @field name {string} : Configuration name. @eg `config.name`
 *     @field cscope {ConfigScope} : Configuration scope. @eg `config.cscope`
 *
 *     @field u {number} : Column index (if cscope == SELECTIVE). @eg `config.u`
 *     @field v {number} : Row index (if cscope == SELECTIVE). @eg `config.v`
 *
 *     @field caction {ConfigAction} : Configuration action. @eg `config.caction`
 *
 *     @field ctransform {boolean} : Enable transform (if caction == MOVE). @eg `config.ctransform`
 *     @field cSelectiveRowColumnLogicReturn {boolean} : Internal control flag. @eg `config.cSelectiveRowColumnLogicReturn`
 *     @field cmoveFrom {MoveFrom} : Reference for movement. @eg `config.cmoveFrom`
 *     @field cdx {ValueWithUnits} : X translation (if ctransform). @eg `config.cdx`
 *     @field cdy {ValueWithUnits} : Y translation (if ctransform). @eg `config.cdy`
 *     @field cdz {ValueWithUnits} : Z translation (if ctransform). @eg `config.cdz`
 *     @field cobAngle {ValueWithUnits} : Rotation angle (if ctransform). @eg `config.cobAngle`
 *     @field coverrideUParameter {boolean} : Overrides u parameter. @eg `config.coverrideUParameter`
 *     @field coverrideVParameter {boolean} : Overrides v parameter. @eg `config.coverrideVParameter`
 *     @field cuParameter {Number} : U parameter on the uv grid. @eg `config.cuParameter`
 *     @field cvParameter {Number} : V parameter on the uv grid. @eg `config.cvParameter`
 *
 *     @field cmirror {boolean} : Enable mirror (if caction == MIRROR). @eg `config.cmirror`
 *     @field cmirrorX {boolean} : Mirror along X axis. @eg `config.cmirrorX`
 *     @field cmirrorY {boolean} : Mirror along Y axis. @eg `config.cmirrorY`
 *     @field cmirrorZ {boolean} : Mirror along Z axis. @eg `config.cmirrorZ`
 *
 *     @field cscale {boolean} : Enable scale (if caction == SCALE). @eg `config.cscale`
 *     @field csortXReturned {Sort} : X-axis sort control (hidden). @eg `config.csortXReturned`
 *     @field csizeX {ValueWithUnits} : Size X (if csortXReturned == PLUS_X). @eg `config.csizeX`
 *     @field csortX {Sort} : X sort option. @eg `config.csortX`
 *
 *     @field csortYReturned {Sort} : Y-axis sort control (hidden). @eg `config.csortYReturned`
 *     @field csizeY {ValueWithUnits} : Size Y (if csortYReturned == PLUS_X). @eg `config.csizeY`
 *     @field csortY {Sort} : Y sort option. @eg `config.csortY`
 *
 *     @field csortZReturned {Sort} : Z-axis sort control (hidden). @eg `config.csortZReturned`
 *     @field csizeZ {ValueWithUnits} : Size Z (if csortZReturned == PLUS_X). @eg `config.csizeZ`
 *     @field csortZ {Sort} : Z sort option. @eg `config.csortZ`
 *
 *     @field cborder {boolean} : Enable border (if caction == OTHER). @eg `config.cborder`
 *     @field cedgeCondition {EdgeCondition} : Edge condition (if cborder). @eg `config.cedgeCondition`
 *     @field cborderLocation {BorderLocation} : Border location (if cborder). @eg `config.cborderLocation`
 *     @field cborderOffset {ValueWithUnits} : Border offset (if cborder). @eg `config.cborderOffset`
 *
 *     @field ccustomParameter {boolean} : Enable custom parameter (if caction == OTHER). @eg `config.ccustomParameter`
 *     @field ccustomParameterID {string} : Custom parameter ID. @eg `config.ccustomParameterID`
 *     @field ccustomParameterUnits {CustomParameterUnits} : Custom parameter units. @eg `config.ccustomParameterUnits`
 *     @field ccustomParameterLength {ValueWithUnits} : Custom parameter length. @eg `config.ccustomParameterLength`
 *     @field ccustomParameterAngle {ValueWithUnits} : Custom parameter angle. @eg `config.ccustomParameterAngle`
 *     @field ccustomParameterInteger {number} : Custom parameter integer value. @eg `config.ccustomParameterInteger`
 *     @field cdelete {boolean} : Enable delete action (if caction == OTHER). @eg `config.cdelete`
 * }}
 * @returns {map} : Configuration map containing all specified settings.
 */
export function configTemplateHelper(context is Context, config is map) returns map
{
    return config;
}

/**
 * Resets the current node to zero position and rotation, and clears all other properties.
 */
function resetNodeToZero(node is map) returns map
{
    // Reset position and rotation.
    node[NODE_PREFIX ~ "dx"] = 0 * inch;
    node[NODE_PREFIX ~ "dy"] = 0 * inch;
    node[NODE_PREFIX ~ "dz"] = 0 * inch;
    node[NODE_PREFIX ~ "rx"] = 0 * degree;
    node[NODE_PREFIX ~ "ry"] = 0 * degree;
    node[NODE_PREFIX ~ "rz"] = 0 * degree;

    // Reset mirror.
    node[NODE_PREFIX ~ "mirror"] = false;
    node[NODE_PREFIX ~ "mirrorX"] = false;
    node[NODE_PREFIX ~ "mirrorY"] = false;
    node[NODE_PREFIX ~ "mirrorZ"] = false;

    // Reset scale.
    node[NODE_PREFIX ~ "scale"] = false;

    // Reset border.
    node[NODE_PREFIX ~ "border"] = false;

    // Reset custom parameter.
    node[NODE_PREFIX ~ "customParameter"] = false;

    // Reset delete.
    node[NODE_PREFIX ~ "delete"] = false;

    return node;
}

/**
 * Handles the "Reset Selected" button click.
 */
function handleResetSelectedButton(definition is map) returns map
{
    if (size(definition.currentNode) > 0)
    {
        definition.currentNode = [resetNodeToZero(definition.currentNode[0])];
    }
    return definition;
}

/**
 * Handles the "Reset All" button click.
 */
function handleResetAllButton(definition is map) returns map
{
    definition.nodeData = {};
    definition.configs = [];

    // Also reset currentNode to zero.
    if (size(definition.currentNode) > 0)
    {
        definition.currentNode = [resetNodeToZero(definition.currentNode[0])];
    }

    return definition;
}

/**
 * Checks if a node has been modified from default values.
 */
function isNodeModified(node is map) returns boolean
{
    // Check Move.
    if (node[NODE_PREFIX ~ "dx"] != 0 * inch || node[NODE_PREFIX ~ "dy"] != 0 * inch || node[NODE_PREFIX ~ "dz"] != 0 * inch)
        return true;
    if (node[NODE_PREFIX ~ "rx"] != 0 * degree || node[NODE_PREFIX ~ "ry"] != 0 * degree || node[NODE_PREFIX ~ "rz"] != 0 * degree)
        return true;

    // Check Mirror, Scale, Other.
    if (node[NODE_PREFIX ~ "mirror"] == true)
        return true;
    if (node[NODE_PREFIX ~ "scale"] == true)
        return true;
    if (node[NODE_PREFIX ~ "border"] == true)
        return true;
    if (node[NODE_PREFIX ~ "customParameter"] == true)
        return true;
    if (node[NODE_PREFIX ~ "delete"] == true)
        return true;

    return false;
}

/**
 * Handles scope change - creates a NEW config with the new scope.
 * NEVER modifies an existing config's scope field - preserves all configs.
 */
function handleScopeChange(definition is map, node is map, oldScope is ConfigScope, oldU is number, oldV is number) returns map
{
    var newScope = node[NODE_PREFIX ~ "scope"];

    // DON'T modify existing config - just create a new one with the new scope
    // The old config is preserved as-is.

    // Find appropriate node coordinates for the new scope.
    var nodeCoords = findNodeForScope(newScope, oldU, oldV, definition.uCount, definition.vCount);
    definition.uNodeIndex = nodeCoords[0];
    definition.vNodeIndex = nodeCoords[1];

    // Update node to reflect new coordinates and scope.
    node[NODE_PREFIX ~ "scope"] = newScope;
    node[NODE_PREFIX ~ "u"] = definition.uNodeIndex;
    node[NODE_PREFIX ~ "v"] = definition.vNodeIndex;
    node[NODE_PREFIX ~ "name"] = getScopeName(newScope, definition.uNodeIndex, definition.vNodeIndex);

    // Check if there's already a config at the new scope/location.
    var matchIndex = findMatchingConfig(definition.configs, newScope, definition.uNodeIndex, definition.vNodeIndex);
    if (matchIndex != -1)
    {
        // Load values from existing config at new location.
        node = syncConfigToNode(definition.configs[matchIndex], node);
    }
    // else: Keep current node values (position, rotation, etc.) - just changed the scope

    // IMPORTANT: Immediately save the new config so visual changes apply
    // This creates a new config with the new scope.
    if (matchIndex == -1 && (isNodeModified(node) || newScope != ConfigScope.SELECTIVE))
    {
        // Create new config with new scope.
        var newConf = syncNodeToConfig(node, {});
        definition.configs = append(definition.configs, newConf);

        // Rebuild nodeData so visual changes appear immediately.
        definition = applyConfigsToNodeData(definition);
    }
    else if (matchIndex != -1)
    {
        // Update existing config and rebuild.
        definition.configs[matchIndex] = syncNodeToConfig(node, definition.configs[matchIndex]);
        definition = applyConfigsToNodeData(definition);
    }

    definition.currentNode = [node];
    return definition;
}

/**
 * Handles value change - updates or creates config.
 */
function handleValueChange(definition is map, node is map, u is number, v is number) returns map
{
    var matchIndex = findMatchingConfig(definition.configs, node[NODE_PREFIX ~ "scope"], u, v);
    if (matchIndex != -1)
    {
        definition.configs[matchIndex] = syncNodeToConfig(node, definition.configs[matchIndex]);
    }
    else if (isNodeModified(node))
    {
        var newConf = syncNodeToConfig(node, {});
        definition.configs = append(definition.configs, newConf);
    }
    return definition;
}

/**
 * Syncs currentNode changes to configs array.
 */
function syncCurrentNodeToConfigs(oldDefinition is map, definition is map) returns map
{
    if (oldDefinition.currentNode == undefined || size(oldDefinition.currentNode) == 0 || size(definition.currentNode) == 0)
        return definition;

    if (definition.currentNode == oldDefinition.currentNode)
        return definition;

    var node = definition.currentNode[0];
    var u = definition.uNodeIndex;
    var v = definition.vNodeIndex;

    // Check if Scope Changed.
    if (node[NODE_PREFIX ~ "scope"] != oldDefinition.currentNode[0][NODE_PREFIX ~ "scope"])
    {
        definition = handleScopeChange(definition, node, oldDefinition.currentNode[0][NODE_PREFIX ~ "scope"], u, v);
    }
    else
    {
        definition = handleValueChange(definition, node, u, v);
    }

    return definition;
}

/**
 * Finds an appropriate node (u, v) for a given config scope.
 * Returns [u, v] coordinates of a node that matches the scope.
 */
function findNodeForScope(scope is ConfigScope, confU is number, confV is number, uCount is number, vCount is number) returns array
{
    if (scope == ConfigScope.ALL)
    {
        // For ALL scope, return corner master (0,0)
        return [0, 0];
    }
    else if (scope == ConfigScope.SELECTIVE)
    {
        // For SELECTIVE, use the config's specified u,v
        return [confU, confV];
    }
    else if (scope == ConfigScope.EVEN_COLUMNS)
    {
        // Find first even column (u=2 if exists, else u=0)
        return [uCount > 2 ? 2 : 0, 0];
    }
    else if (scope == ConfigScope.ODD_COLUMNS)
    {
        // Find first odd column (u=1 if exists)
        return [uCount > 1 ? 1 : 0, 0];
    }
    else if (scope == ConfigScope.EVEN_ROWS)
    {
        // Find first even row (v=2 if exists, else v=0)
        return [0, vCount > 2 ? 2 : 0];
    }
    else if (scope == ConfigScope.ODD_ROWS)
    {
        // Find first odd row (v=1 if exists)
        return [0, vCount > 1 ? 1 : 0];
    }

    return [0, 0]; // Fallback to corner master.
}

/**
 * Syncs configs back to currentNode (after configs array edited in UI).
 */
function syncConfigsToCurrentNode(definition is map) returns map
{
    if (size(definition.currentNode) == 0)
        return definition;

    var node = definition.currentNode[0];
    if (node[NODE_PREFIX ~ "scope"] == undefined)
        node[NODE_PREFIX ~ "scope"] = ConfigScope.SELECTIVE;

    var matchIndex = findMatchingConfig(definition.configs, node[NODE_PREFIX ~ "scope"], definition.uNodeIndex, definition.vNodeIndex);
    if (matchIndex != -1)
    {
        node = syncConfigToNode(definition.configs[matchIndex], node);
        definition.currentNode = [node];
    }

    return definition;
}

/**
 * Handles regeneration when face or dimensions change.
 */
function handleRegeneration(context is Context, id is Id, oldDefinition is map, definition is map) returns map
{
    definition = handleFacesAndUVData(context, id, definition);
    definition = applyConfigsToNodeData(definition);
    definition = syncConfigsToCurrentNode(definition);
    return definition;
}

/**
 * Handles quick rotate button - rotates by 90 degrees.
 */
function handleQuickRotate(definition is map) returns map
{
    definition.rotation += 90 * degree;
    if (definition.rotation >= 360 * degree)
        definition.rotation -= 360 * degree;
    return definition;
}

/**
 * Sets default texture when user clicks a label.
 */
function handleTextureLabels(definition is map) returns map
{
    if (definition.texture == Texture.LABEL_CUSTOM)
        definition.texture = Texture.CUSTOM;
    else if (definition.texture == Texture.LABEL_ARCHITECTURAL)
        definition.texture = Texture.BRICK;
    else if (definition.texture == Texture.LABEL_NATURAL)
        definition.texture = Texture.GRASS;
    else if (definition.texture == Texture.LABEL_SHAPES)
        definition.texture = Texture.SQUARE;

    return definition;
}

/**
 * Updates config names based on scope.
 */
function updateConfigNames(definition is map) returns map
{
    for (var g = 0; g < size(definition.configs); g += 1)
    {
        var conf = definition.configs[g];
        definition.configs[g][CONFIG_PREFIX ~ "name"] = getScopeName(
            conf[CONFIG_PREFIX ~ "scope"],
            conf[CONFIG_PREFIX ~ "u"],
            conf[CONFIG_PREFIX ~ "v"]
            );
    }
    return definition;
}

/**
 * Processes config array when changes detected - updates auto-scale and UI flags.
 */
function processConfigArray(context is Context, id is Id, oldDefinition is map, definition is map) returns map
{
    if (!arrayParameterChanges(oldDefinition.configs, definition.configs))
        return definition;

    const autoScale = autoScale(context, id, definition.Face, definition.uCount, definition.vCount, definition.patternType, definition.texture);

    for (var g = 0; g < size(definition.configs); g += 1)
    {
        // Set SelectiveRowColumnLogicReturn flag for UI.
        if (definition.configs[g][CONFIG_PREFIX ~ "scope"] == ConfigScope.SELECTIVE ||
            definition.configs[g].u != 0 ||
            definition.configs[g].v != 0 ||
            definition.uCount == 1 ||
            definition.vCount == 1)
        {
            definition.configs[g][CONFIG_PREFIX ~ "SelectiveRowColumnLogicReturn"] = true;
        }

        if (definition.configs[g][CONFIG_PREFIX ~ "scale"])
        {
            // Auto-scale X.
            if (oldDefinition.configs[g][CONFIG_PREFIX ~ "sizeX"] == .999 * inch || definition.configs[g][CONFIG_PREFIX ~ "sortX"] == Sort.PLUS_Y)
                definition.configs[g][CONFIG_PREFIX ~ "sizeX"] = autoScale.x;
            if (oldDefinition.configs[g][CONFIG_PREFIX ~ "sortX"] != definition.configs[g][CONFIG_PREFIX ~ "sortX"])
                definition.configs[g][CONFIG_PREFIX ~ "sortXReturned"] = definition.configs[g][CONFIG_PREFIX ~ "sortX"];

            // Auto-scale Y.
            if (oldDefinition.configs[g][CONFIG_PREFIX ~ "sizeY"] == .999 * inch || definition.configs[g][CONFIG_PREFIX ~ "sortY"] == Sort.PLUS_Y)
                definition.configs[g][CONFIG_PREFIX ~ "sizeY"] = autoScale.y;
            if (oldDefinition.configs[g][CONFIG_PREFIX ~ "sortY"] != definition.configs[g][CONFIG_PREFIX ~ "sortY"])
                definition.configs[g][CONFIG_PREFIX ~ "sortYReturned"] = definition.configs[g][CONFIG_PREFIX ~ "sortY"];

            // Auto-scale Z.
            if (oldDefinition.configs[g][CONFIG_PREFIX ~ "sizeZ"] == .999 * inch || definition.configs[g][CONFIG_PREFIX ~ "sortZ"] == Sort.PLUS_Y)
                definition.configs[g][CONFIG_PREFIX ~ "sizeZ"] = autoScale.z;
            if (oldDefinition.configs[g][CONFIG_PREFIX ~ "sortZ"] != definition.configs[g][CONFIG_PREFIX ~ "sortZ"])
                definition.configs[g][CONFIG_PREFIX ~ "sortZReturned"] = definition.configs[g][CONFIG_PREFIX ~ "sortZ"];
        }
    }

    return definition;
}

//_______________________________________________________________________________________________________________________________________________
//
// CORE LOGIC HELPERS
//_______________________________________________________________________________________________________________________________________________

function convertMatrixNodeData(nodeData) returns map
{
    if (nodeData == {} || nodeData.originMatrix[0][0] == 0)
        return nodeData;

    const uQty = size(nodeData.originMatrix);
    const vQty = size(nodeData.originMatrix[0]);

    for (var u = 0; u < uQty; u += 1)
    {
        for (var v = 0; v < vQty; v += 1)
        {
            nodeData.originMatrix[u][v] = nodeData.originMatrix[u][v] as Vector;
            nodeData.triadMapMatrix[u][v].base = nodeData.triadMapMatrix[u][v].base as CoordSystem;
        }
    }

    return nodeData;
}

function convertArrayNodeDataOrigins(originArray) returns array
{
    const qtyOrigin = size(originArray);

    for (var i = 0; i < qtyOrigin; i += 1)
    {
        originArray[i] = originArray[i] as Vector;
    }

    return originArray;
}

function calculateUVCount(context is Context, definition is map, rotation is ValueWithUnits, evFaces is array, qty is number) returns map
{
    for (var i = 0; i < qty; i += 1)
    {
        const thisFace = evFaces[i];

        if (definition.uInput || definition.vInput)
        {
            var sumUCount = 0;
            var sumVCount = 0;
            var validSamples = 0;
            const samples = 5; // 5x5 grid = 25 samples

            const loopRotation = rotation + 90 * degree;
            const cosTheta = cos(loopRotation);
            const sinTheta = sin(loopRotation);

            for (var uStep = 0; uStep < samples; uStep += 1)
            {
                for (var vStep = 0; vStep < samples; vStep += 1)
                {
                    // Pad range 0.05 to 0.95.
                    const tU = 0.05 + (uStep / (samples - 1)) * 0.90;
                    const tV = 0.05 + (vStep / (samples - 1)) * 0.90;
                    const dt = 0.01;

                    // Centered
                    const cU = tU - 0.5;
                    const cV = tV - 0.5;

                    const centered = [
                            [cU, cV],
                            [cU, cV + dt],
                            [cU + dt, cV]
                        ];

                    const rotated = [
                            vector(centered[0][0] * cosTheta - centered[0][1] * sinTheta + 0.5,
                            centered[0][0] * sinTheta + centered[0][1] * cosTheta + 0.5),
                            vector(centered[1][0] * cosTheta - centered[1][1] * sinTheta + 0.5,
                            centered[1][0] * sinTheta + centered[1][1] * cosTheta + 0.5),
                            vector(centered[2][0] * cosTheta - centered[2][1] * sinTheta + 0.5,
                            centered[2][0] * sinTheta + centered[2][1] * cosTheta + 0.5)
                        ];

                    try
                    {
                        const solverPlanes = evFaceTangentPlanes(context, {
                                    "face" : thisFace,
                                    "parameters" : rotated
                                });

                        const base = solverPlanes[0].origin;
                        const uTest = solverPlanes[1].origin;
                        const vTest = solverPlanes[2].origin;

                        const uDistance = evDistance(context, { "side0" : base, "side1" : uTest }).distance;
                        const vDistance = evDistance(context, { "side0" : base, "side1" : vTest }).distance;

                        if (uDistance > 1e-10 * meter && vDistance > 1e-10 * meter)
                        {
                            const uCalculated = (dt / uDistance) * definition.uWidth;
                            const vCalculated = (dt / vDistance) * definition.vWidth;

                            sumUCount += (1 / uCalculated);
                            sumVCount += (1 / vCalculated);
                            validSamples += 1;
                        }
                    }
                    catch
                    {
                        // Skip invalid.
                    }
                }
            }

            if (validSamples > 0)
            {
                if (definition.uInput)
                    definition.uCount = ceil(sumUCount / validSamples);
                if (definition.vInput)
                    definition.vCount = ceil(sumVCount / validSamples);
            }
        }
    }

    return definition;
}

/*
   This is run in the feature body as well as edit logic, be mindful of how the main definition is modified
 */
function handleFacesAndUVData(context, id, definition) returns map
{
    const ownerBody = qOwnerBody(definition.Face);
    var toDelete = qNothing();
    var faces = definition.Face;
    var flipNormal = false;
    var rotation = definition.rotation;

    // Correct out of bounds uv node index.
    if (definition.uNodeIndex > definition.uCount)
        definition.uNodeIndex = definition.uCount;

    if (definition.vNodeIndex > definition.vCount)
        definition.vNodeIndex = definition.vCount;

    if (definition.approximateFaces) // && size(evaluateQuery(context, definition.Face)) > 1
    {
        try
        {
            const showDebugPoints = false;
            APPROX::ApproximateFaceFunction(context, id + "approx", showDebugPoints, {
                        "operationType" : APPROX::OperationType.CONSTRAINED_SURFACE,
                        "samples" : definition.faceSamples,
                        "border" : definition.sampleBorder,
                        "replaceFaces" : true,
                        "includeVerticesM" : true,
                        "sampleExternalBoundaryEdgesM" : true,
                        "edgeSamplesM" : 3,
                        "edgeClearanceM" : 20,
                        "sampleInternalBoundaryEdgesM" : false,
                        "edgeSamplesInternalM" : 3,
                        "edgeClearanceInternalM" : 20,
                        "trimToBoundary" : true,
                        "smooth" : true,
                        "tolerance" : 0.05 * inch,
                        "faces" : [{
                                "thisFaces" : faces,
                                "overrideSettings" : false,
                                "uSamples" : 3,
                                "vSamples" : 3,
                                "b1" : 20,
                                "b2" : 20,
                                "b3" : 20,
                                "b4" : 20,
                                "includeVertices" : true,
                                "sampleExternalBoundaryEdges" : false,
                                "edgeSamples" : 3,
                                "edgeClearance" : 20,
                                "sampleInternalBoundaryEdges" : false,
                                "edgeSamplesInternal" : 3,
                                "edgeClearanceInternal" : 20 }]
                    });

            faces = qCreatedBy(id + "approx", EntityType.FACE);
            toDelete = qUnion([toDelete, qCreatedBy(id + "approx", EntityType.BODY)]);

            // Check direction of surface, flip normals if facing wrong way.
            const checkOffset = 1 * inch;
            const checkDistance = 5 * inch;
            const checkPlane = evFaceTangentPlane(context, {
                        "face" : faces,
                        "parameter" : vector(0.5, 0.5)
                    });

            const checkOrigin = checkPlane.origin + checkPlane.normal * checkOffset;

            const raycast = evRaycast(context, {
                        "entities" : ownerBody,
                        "ray" : line(checkOrigin, checkPlane.normal * checkDistance),
                        "closest" : false
                    });

            const qtyRaycast = size(raycast);

            for (var i = 0; i < qtyRaycast; i += 1)
            {
                const thisBody = qOwnerBody(raycast[i].entity);
                const previousFlipNormal = flipNormal;
                flipNormal = !isQueryEmpty(context, qIntersection([ownerBody, thisBody]));

                if (flipNormal != previousFlipNormal)
                    break;
            }
        }
        catch
        {
            reportFeatureWarning(context, id, "Approximate faces failed, please adjust face samples or use the Approximate face feature separately for more control. https://forum.onshape.com/discussion/28288/approximate-face-new-custom-feature/p1?new=1");
        }
    }

    const evFaces = evaluateQuery(context, faces);
    const qty = size(evFaces);

    definition = calculateUVCount(context, definition, rotation, evFaces, qty);



    /* exampleConfig = {
       "name" : config.name,
       "configScope" : config.configScope,
       "u" : config.u,
       "v" : config.v,
       "configAction" : config.configAction,
       "transform" : config.transform,
       "selectiveRowColumnLogicReturn" : config.selectiveRowColumnLogicReturn,
       "moveFrom" : config.moveFrom,
       "dx" : config.dx,
       "dy" : config.dy,
       "dz" : config.dz,
       "obAngle" : config.obAngle,
       "overrideUParameter" : config.overrideUParameter,
       "overrideVParameter" : config.overrideVParameter,
       "uParameter" : config.uParameter,
       "vParameter" : config.vParameter,
       "mirror" : config.mirror,
       "mirrorX" : config.mirrorX,
       "mirrorY" : config.mirrorY,
       "mirrorZ" : config.mirrorZ,
       "scale" : config.scale,
       "sortXReturned" : config.sortXReturned,
       "sizeX" : config.sizeX,
       "sortX" : config.sortX,
       "sortYReturned" : config.sortYReturned,
       "sizeY" : config.sizeY,
       "sortY" : config.sortY,
       "sortZReturned" : config.sortZReturned,
       "sizeZ" : config.sizeZ,
       "sortZ" : config.sortZ,
       "border" : config.border,
       "edgeCondition" : config.edgeCondition,
       "borderLocation" : config.borderLocation,
       "borderOffset" : config.borderOffset,
       "customParameter" : config.customParameter,
       "customParameterID" : config.customParameterID,
       "customParameterUnits" : config.customParameterUnits,
       "customParameterLength" : config.customParameterLength,
       "customParameterAngle" : config.customParameterAngle,
       "customParameterInteger" : config.customParameterInteger,
       "delete" : config.delete };
     */

    // Initialize matrix.
    var parameterMatrix = zeroMatrix(definition.uCount, definition.vCount);
    var tangentPlanesMatrix = parameterMatrix;

    if (definition.nodeData == {})
    {
        definition.nodeData.originMatrix = parameterMatrix;
        definition.nodeData.triadMapMatrix = parameterMatrix;
    }

    const targetUCount = definition.uCount + 1; // Add 1 for the border master nodes.
    const targetVCount = definition.vCount + 1;

    // Resize matrix to match uv count (If matrix is too large)
    while (size(definition.nodeData.originMatrix) > targetUCount)
        definition.nodeData.originMatrix = removeElementAt(definition.nodeData.originMatrix, size(definition.nodeData.originMatrix) - 1);

    while (size(definition.nodeData.triadMapMatrix) > targetUCount)
        definition.nodeData.triadMapMatrix = removeElementAt(definition.nodeData.triadMapMatrix, size(definition.nodeData.triadMapMatrix) - 1);

    // Resize matrix to match uv count (If matrix is too small)
    for (var u = 0; u < targetUCount; u += 1)
    {
        if (u >= size(definition.nodeData.originMatrix))
        {
            definition.nodeData.originMatrix = append(definition.nodeData.originMatrix, makeArray(targetVCount, 0));
            definition.nodeData.triadMapMatrix = append(definition.nodeData.triadMapMatrix, makeArray(targetVCount, 0));
        }

        // Trim excess v elements in row.
        while (size(definition.nodeData.originMatrix) > targetUCount)
            definition.nodeData.originMatrix = removeElementAt(definition.nodeData.originMatrix, size(definition.nodeData.originMatrix) - 1);

        while (size(definition.nodeData.triadMapMatrix) > targetUCount)
            definition.nodeData.triadMapMatrix = removeElementAt(definition.nodeData.triadMapMatrix, size(definition.nodeData.triadMapMatrix) - 1);

        for (var v = 0; v < targetVCount; v += 1)
        {
            if (v >= size(definition.nodeData.originMatrix[u]))
                definition.nodeData.originMatrix[u] = append(definition.nodeData.originMatrix[u], 0);

            if (v >= size(definition.nodeData.triadMapMatrix[u]))
                definition.nodeData.triadMapMatrix[u] = append(definition.nodeData.triadMapMatrix[u], 0);
        }
    }

    var configs = definition.configs;
    const qtyConfigs = size(configs);

    // Create tangent planes.
    for (var i = 0; i < qty; i += 1)
    {
        const thisFace = evFaces[i];

        // rotation += 90 * degree;
        const cosTheta = cos(rotation);
        const sinTheta = sin(rotation);

        for (var u = 0; u < definition.uCount; u += 1)
        {
            const uIsEven = isEven(u);
            const uIsOdd = !uIsEven;

            for (var v = 0; v < definition.vCount; v += 1)
            {
                const vIsEven = isEven(v);
                const vIsOdd = !vIsEven;

                // Base normalized UV.
                var uNorm = (definition.uCount > 1) ? u / (definition.uCount - 1) : 0.5;
                var vNorm = (definition.vCount > 1) ? v / (definition.vCount - 1) : 0.5;

                var centeredU = uNorm - 0.5;
                var centeredV = vNorm - 0.5;

                // Apply rotation.
                var rotatedU = centeredU * cosTheta - centeredV * sinTheta + 0.5;
                var rotatedV = centeredU * sinTheta + centeredV * cosTheta + 0.5;

                // Pattern-specific adjustment.
                if (definition.patternType == Pattern.GRID_RECTANGULAR)
                {
                    // Standard rectangular grid — no further offset needed.
                }
                else if (definition.patternType == Pattern.GRID_CIRCULAR)
                {
                    // // Convert grid index to polar coordinates
                    // var radius = uNorm; // Radial position from center (0 at center, 1 at edge)
                    // var angle = 2 * PI * vNorm * radian; // Angle with radian units

                    // // Convert polar coordinates to Cartesian (centered in [0, 1] range)
                    // rotatedU = 0.5 + radius * cos(angle);
                    // rotatedV = 0.5 + radius * sin(angle);
                }

                else if (definition.patternType == Pattern.STAGGERED_U)
                {
                    const vSpacing = (definition.vCount > 1) ? 1 / (definition.vCount - 1) : 0;

                    if (vIsOdd)
                        rotatedV += vSpacing / 4;
                    else
                        rotatedV -= vSpacing / 4;
                }
                else if (definition.patternType == Pattern.STAGGERED_V)
                {
                    const uSpacing = (definition.uCount > 1) ? 1 / (definition.uCount - 1) : 0;

                    if (uIsOdd)
                        rotatedU += uSpacing / 4;
                    else
                        rotatedU -= uSpacing / 4;
                }
                else if (definition.patternType == Pattern.SUNFLOWER_FIBONACCI)
                {
                    // Auto-detect surface type for correct mapping
                    // Polar Mapping (Seamless) for Spheres, Cylinders, Cones, Toruses, Revolved
                    // Cartesian Mapping (Standard) for Planes, Extrusions, Freeform.
                    const isPolar = !isQueryEmpty(context, qGeometry(thisFace, GeometryType.SPHERE)) ||
                        !isQueryEmpty(context, qGeometry(thisFace, GeometryType.CYLINDER)) ||
                        !isQueryEmpty(context, qGeometry(thisFace, GeometryType.CONE)) ||
                        !isQueryEmpty(context, qGeometry(thisFace, GeometryType.TORUS)) ||
                        !isQueryEmpty(context, qGeometry(thisFace, GeometryType.REVOLVED));

                    const totalPoints = definition.uCount * definition.vCount;
                    const flatIndex = u * definition.vCount + v;

                    const goldenAngle = PI * (3 - sqrt(5)) * radian; // ≈ 137.5°
                    const theta = flatIndex * goldenAngle + rotation;
                    const r = sqrt(flatIndex / totalPoints);

                    if (isPolar)
                    {
                        // Polar Mapping: Map Angle to U (wrapping), Radius to V (pole to rim)
                        var uParam = ((theta / radian) % (2 * PI)) / (2 * PI);
                        if (uParam < 0)
                            uParam += 1.0;

                        rotatedU = uParam;
                        rotatedV = r;
                    }
                    else
                    {
                        // Cartesian Mapping: Circle in Square.
                        rotatedU = 0.5 + r * cos(theta) * 0.5;
                        rotatedV = 0.5 + r * sin(theta) * 0.5;
                    }
                }
                else if (definition.patternType == Pattern.CHEVRON)
                {
                    // Zigzag pattern: shift every other row up/down.
                    if (uIsOdd)
                        rotatedV += (1.0 / definition.vCount) * 0.5;
                    else
                        rotatedV -= (1.0 / definition.vCount) * 0.5;
                }

                // Final UV vector after pattern adjustment.
                var uvVec = vector(rotatedU, rotatedV);
                parameterMatrix[u][v] = uvVec;

                // Inject override configs here.
                for (var i = 0; i < qtyConfigs; i += 1)
                {
                    // Custom per-point config overrides can go here.
                }
            }

            try
            {
                tangentPlanesMatrix[u] = evFaceTangentPlanes(context, {
                            "face" : thisFace,
                            "parameters" : parameterMatrix[u],
                            "returnUndefinedOutsideFace" : false
                        });
            }
            catch
            {
                for (var v = 0; v < definition.vCount; v += 1)
                {
                    try
                    {
                        tangentPlanesMatrix[u][v] = evFaceTangentPlane(context, {
                                    "face" : thisFace,
                                    "parameter" : parameterMatrix[u][v],
                                    "returnUndefinedOutsideFace" : false
                                });
                    }
                    catch
                    {
                        if (v > 0)
                            tangentPlanesMatrix[u][v] = tangentPlanesMatrix[u][v - 1];
                    }
                }
            }
        }

        const borderManipOffset = 2 * inch;

        // Step 1: Add new plane at the RIGHT of each row (prepend a new column at index 0)
        // Step 1: Add new plane at the RIGHT of each row
        // We need to find *some* valid plane in the row to use as reference.
        for (var u = 0; u < definition.uCount; u += 1)
        {
            var refPlane = undefined;
            // Find first valid plane in this row.
            for (var v = 0; v < definition.vCount; v += 1)
            {
                if (tangentPlanesMatrix[u][v] != undefined)
                {
                    refPlane = tangentPlanesMatrix[u][v];
                    break;
                }
            }

            var newPlane = undefined;
            if (refPlane != undefined)
            {
                const origin = planeToWorld(refPlane, vector(borderManipOffset * sinTheta, -borderManipOffset * cosTheta));
                newPlane = plane(origin, refPlane.normal, refPlane.x);
            }
            // If the whole row is clipped (refPlane is undefined), we insert undefined.
            tangentPlanesMatrix[u] = insertElementAt(tangentPlanesMatrix[u], 0, newPlane);
        }

        // Step 2: Add a new BOTTOM row.
        var newRow = [];
        for (var v = 0; v < definition.vCount + 1; v += 1)
        {
            var refPlane = undefined;
            // Find first valid plane in this column (checking all u rows)
            for (var u = 0; u < definition.uCount; u += 1)
            {
                if (tangentPlanesMatrix[u][v] != undefined)
                {
                    refPlane = tangentPlanesMatrix[u][v];
                    break;
                }
            }

            var newPlane = undefined;
            if (refPlane != undefined)
            {
                const origin = planeToWorld(refPlane, vector(-borderManipOffset * cosTheta, -borderManipOffset * sinTheta));
                newPlane = plane(origin, refPlane.normal, refPlane.x);
            }
            newRow = append(newRow, newPlane);
        }

        tangentPlanesMatrix = insertElementAt(tangentPlanesMatrix, 0, newRow);

        const qtyUPlanes = size(tangentPlanesMatrix);
        const qtyVPlanes = size(tangentPlanesMatrix[0]);

        // Manipulate the position and rotation.
        for (var u = 0; u < qtyUPlanes; u += 1)
        {
            for (var v = 0; v < qtyVPlanes; v += 1)
            {
                const p = tangentPlanesMatrix[u][v];

                // Culling: Skip instances that fell off the surface and couldn't be wrapped.
                if (p == undefined)
                    continue;

                var thisCsys = coordSystem(p);
                thisCsys = rotationAround(line(p.origin, p.normal), rotation) * thisCsys;
                thisCsys = flipNormal ? coordSystem(thisCsys.origin, -1 * thisCsys.xAxis, -1 * thisCsys.zAxis) : thisCsys;

                if (definition.nodeData.triadMapMatrix[u][v] == 0)
                {
                    var triadData = {
                        "dx" : 0 * inch,
                        "dy" : 0 * inch,
                        "dz" : 0 * inch,
                        "base" : thisCsys, // Set base only once here.
                        "transform" : identityTransform(),
                        "rotationMatrix" : undefined
                    };
                    definition.nodeData.triadMapMatrix[u][v] = triadData;
                    definition.nodeData.originMatrix[u][v] = thisCsys.origin;
                }

                definition.nodeData.triadMapMatrix[u][v].base = thisCsys;

                // RESET offsets to 0 so we don't stack on top of old data or persistent state.
                definition.nodeData.triadMapMatrix[u][v].dx = 0 * inch;
                definition.nodeData.triadMapMatrix[u][v].dy = 0 * inch;
                definition.nodeData.triadMapMatrix[u][v].dz = 0 * inch;
                definition.nodeData.triadMapMatrix[u][v].rotationMatrix = undefined;

                // Apply Configurations (Group Scopes)
                for (var g = 0; g < qtyConfigs; g += 1)
                {
                    var conf = configs[g];
                    var scope = conf[CONFIG_PREFIX ~ "scope"];
                    var confU = conf[CONFIG_PREFIX ~ "u"];
                    var confV = conf[CONFIG_PREFIX ~ "v"];

                    if (shouldApplyConfigToNode(scope, confU, confV, u, v))
                    {
                        // Only apply position data if it exists (may be undefined when Action != MOVE)
                        var dx = conf[CONFIG_PREFIX ~ "dx"];
                        var dy = conf[CONFIG_PREFIX ~ "dy"];
                        var dz = conf[CONFIG_PREFIX ~ "dz"];

                        if (dx != undefined && dy != undefined && dz != undefined)
                        {
                            definition.nodeData.triadMapMatrix[u][v].dx += dx;
                            definition.nodeData.triadMapMatrix[u][v].dy += dy;
                            definition.nodeData.triadMapMatrix[u][v].dz += dz;
                        }

                        // Combine rotations (simplified accumulation for now, ideal handles matrix mult)
                        var confRx = conf[CONFIG_PREFIX ~ "rx"];
                        var confRy = conf[CONFIG_PREFIX ~ "ry"];
                        var confRz = conf[CONFIG_PREFIX ~ "rz"];

                        if (confRx != undefined && confRy != undefined && confRz != undefined &&
                            (confRx != 0 * degree || confRy != 0 * degree || confRz != 0 * degree))
                        {
                            var currentRot = definition.nodeData.triadMapMatrix[u][v].rotationMatrix;
                            var currentMatrix = (currentRot == undefined) ? identityMatrix(3) : matrix(currentRot);
                            var configMatrix = eulerToRotationMatrix(confRx, confRy, confRz);
                            // CRITICAL: Transpose to match storage convention (manipulator stores transpose)
                            definition.nodeData.triadMapMatrix[u][v].rotationMatrix = transpose(currentMatrix * configMatrix);
                        }
                    }
                }

                /*
                   Apply additional column or row or entire uv offsets based on the master nodes
                   Only apply offset if this u or v is not equal to the selected u or v master,
                   /*
                   Pure Config Summation Logic
                   (Inheritance removed to match Config Array UI behavior)
                 */


                // Compute cumulative local offset.
                var dx = definition.nodeData.triadMapMatrix[u][v].dx;
                var dy = definition.nodeData.triadMapMatrix[u][v].dy;
                var dz = definition.nodeData.triadMapMatrix[u][v].dz;

                // Rotation matrix.
                const transformLinear = toWorld(thisCsys).linear;

                const rotatedXAxis = definition.nodeData.triadMapMatrix[u][v].rotationMatrix == undefined ?
                    thisCsys.xAxis :
                    transformLinear * vector(transpose(matrix(definition.nodeData.triadMapMatrix[u][v].rotationMatrix))[0]);

                const rotatedZAxis = definition.nodeData.triadMapMatrix[u][v].rotationMatrix == undefined ?
                    thisCsys.zAxis :
                    transformLinear * vector(transpose(matrix(definition.nodeData.triadMapMatrix[u][v].rotationMatrix))[2]);

                // Position transform (only applying offsets to base position)
                const newOrigin = toWorld(thisCsys, vector(dx, dy, dz));
                const csysPlane = plane(newOrigin, rotatedZAxis, rotatedXAxis);
                thisCsys = coordSystem(csysPlane);
                tangentPlanesMatrix[u][v] = plane(thisCsys);

                var localDirection = vector(dx, dy, dz);
                definition.nodeData.triadMapMatrix[u][v].transform = transform(localDirection);
                definition.nodeData.originMatrix[u][v] = thisCsys.origin;

                if (u == 0 && v != 0)
                    addDebugPoint(context, thisCsys.origin, DebugColor.CYAN);

                if (v == 0 && u != 0)
                    addDebugPoint(context, thisCsys.origin, DebugColor.MAGENTA);

                if (v == 0 && u == 0)
                    addDebugPoint(context, thisCsys.origin, DebugColor.YELLOW);

            }
        }
    }

    if (!isQueryEmpty(context, toDelete))
    {
        opDeleteBodies(context, id + "deleteBodiesCleanUp", {
                    "entities" : toDelete
                });
    }

    return definition;
}

// TODO:
// CONTINUE:
// Returns the min and max parameter at the specified u or v position.
// For example if a V value of (0, 0.75) is given, this will return the min and max U values on the face.
function getFaceParameterBoundariesAlongUV(context is Context, face is Query, UOrVPos is Vector) returns array
{

}

//_______________________________________________________________________________________________________________________________________________
//
// GEOMETRIC & UTILITY HELPERS
//_______________________________________________________________________________________________________________________________________________


function booleanOperation(context is Context, id is Id, bool, face, parts, mergeScope, keepTools, keepTargets)
{
    if (bool != BoolOpts.SPLIT)
    {
        if (bool != BoolOpts.NEW_BODIES)
        {
            var boolType;
            var boolDef;

            if (bool == BoolOpts.SUBTRACT)
            {
                addDebugEntities(context, parts, DebugColor.YELLOW); // Show what is being removed.

                boolType = BooleanOperationType.SUBTRACTION;
                boolDef = {
                        "tools" : parts,
                        "targets" : mergeScope,
                        "operationType" : boolType,
                        "targetsAndToolsNeedGrouping" : true,
                        "keepTools" : true
                    };
            }

            else if (bool == BoolOpts.ADD)
            {
                boolType = BooleanOperationType.UNION;

                if (size(evaluateQuery(context, mergeScope)) != 0)
                {
                    boolDef = {
                            "tools" : parts,
                            "targets" : mergeScope,
                            "operationType" : boolType,
                            "targetsAndToolsNeedGrouping" : true
                        };
                }
                else
                {
                    boolDef = {
                            "tools" : qSubtraction(parts, evaluateQuery(context, parts)[0]),
                            "targets" : evaluateQuery(context, parts)[0],
                            "operationType" : boolType,
                            "targetsAndToolsNeedGrouping" : true
                        };
                }
            }
            else if (bool == BoolOpts.INTERSECT)
            {
                // Reference Onshape library source
                // https://cad.onshape.com/documents/12312312345abcabcabcdeff/w/a855e4161c814f2e9ab3698a/e/4eea9f271b60454e84089e38

                opPattern(context, id + "bodyCopy", {
                            "entities" : mergeScope,
                            "transforms" : [identityTransform()],
                            "instanceNames" : ["copy"]
                        });

                const copy = qCreatedBy(id + "bodyCopy", EntityType.BODY);

                addDebugEntities(context, parts, DebugColor.YELLOW);

                boolType = BooleanOperationType.SUBTRACT_COMPLEMENT;
                boolDef = {
                        "tools" : parts,
                        "targets" : copy,
                        "operationType" : boolType,
                        "targetsAndToolsNeedGrouping" : true,
                        "keepTools" : true
                    };
            }

            try
            {
                opBoolean(context, id + "boolean1", boolDef);
            }
            catch
            {

            }
        }
    }
    else if (bool == BoolOpts.SPLIT)
    {
        addDebugEntities(context, parts, DebugColor.YELLOW); // Show splitting parts.
        const faceTools = qOwnedByBody(parts, EntityType.FACE);

        // Reference: Wood Grain by Tim Rice, Thanks Tim!
        // https://cad.onshape.com/documents/f5cd9f4b2ec8e9eea7266f1e/v/7b36726274b62ee2f6b6f979/e/4626b80fb148952bd0b75c92

        opSplitFace(context, id + "splitFace1", {
                    "faceTargets" : face,
                    "faceTools" : faceTools
                });
    }

    if (bool == BoolOpts.SUBTRACT || bool == BoolOpts.INTERSECT || bool == BoolOpts.SPLIT)
    {
        if (!keepTools)
        {
            opDeleteBodies(context, id + "deleteBodies1", {
                        "entities" : parts
                    });
        }
        if (!keepTargets && bool == BoolOpts.INTERSECT)
        {
            opDeleteBodies(context, id + "deleteBodies2", {
                        "entities" : mergeScope
                    });
        }
    }

}

function autoScale(context is Context, id is Id, surface, uCount, vCount, patternType, texture)
{
    var autoScale = {};
    var xSplineResolution = 10;
    var ySplineResolution = 10;
    var xSamples = [];
    var ySamples = [];
    var boundaryX;
    var boundaryY;

    for (var i = 0; i < 2; i += 1)
    {
        var resolution = i == 0 ? xSplineResolution : ySplineResolution;

        for (var k = 0; k < resolution + 1; k += 1)
        {
            var parameter = i == 0 ? vector(1 / resolution * k, 0) : vector(0, 1 / resolution * k);
            const plane0 = evFaceTangentPlane(context, {
                        "face" : surface,
                        "parameter" : parameter
                    });

            if (i == 0)
            {
                xSamples = append(xSamples, plane0.origin);
            }
            else if (i == 1)
            {
                ySamples = append(ySamples, plane0.origin);
            }
        }
    }

    opFitSpline(context, id + "fitSplineX", {
                "points" : xSamples
            });
    opFitSpline(context, id + "fitSplineY", {
                "points" : ySamples
            });
    boundaryX = evLength(context, {
                "entities" : qCreatedBy(id + "fitSplineX", EntityType.EDGE)
            });
    boundaryY = evLength(context, {
                "entities" : qCreatedBy(id + "fitSplineY", EntityType.EDGE)
            });
    opDeleteBodies(context, id + "deleteSplines", {
                "entities" : qUnion([qCreatedBy(id + "fitSplineX", EntityType.EDGE), qCreatedBy(id + "fitSplineY", EntityType.EDGE)])
            });

    // Scale Z presets.
    var scaleZPreset = TEXTURE_SIZE_Z_MAP[texture];

    autoScale.x = boundaryX / uCount;
    autoScale.y = boundaryY / vCount;
    autoScale.z = scaleZPreset == 0 * inch ? autoScale.x / 2 : scaleZPreset;
    autoScale.boundaryX = boundaryX;
    autoScale.boundaryY = boundaryY;

    return autoScale;
}

function sortButtons(context is Context, id is Id, sortXReturned, sortYReturned, sortZReturned, userScaleX, userScaleY, userScaleZ, autoScale)
{
    var newSizes = {};
    newSizes.sizeX;
    newSizes.sizeY;
    newSizes.sizeZ;

    if (sortXReturned == Sort.PLUS_X) // User input.
    {
        newSizes.sizeX = userScaleX;
    }
    else if (sortXReturned == Sort.PLUS_Y) // Auto
    {
        newSizes.sizeX = autoScale.x;
    }
    else if (sortXReturned == Sort.MINUS_X) // Equals y.
    {
        if (sortYReturned == Sort.PLUS_X)
        {
            newSizes.sizeX = userScaleY;
        }
        if (sortYReturned == Sort.PLUS_Y)
        {
            newSizes.sizeX = autoScale.y;
        }
    }
    else if (sortXReturned == Sort.MINUS_Y)
    {
        if (sortZReturned == Sort.PLUS_X)
        {
            newSizes.sizeX = userScaleZ;
        }
        if (sortZReturned == Sort.PLUS_Y)
        {
            newSizes.sizeX = autoScale.z;
        }
    }

    //___________________________________________________________

    if (sortYReturned == Sort.PLUS_X)
    {
        newSizes.sizeY = userScaleY;
    }
    else if (sortYReturned == Sort.PLUS_Y)
    {
        newSizes.sizeY = autoScale.y;
    }
    else if (sortYReturned == Sort.MINUS_X)
    {
        if (sortXReturned == Sort.PLUS_X)
        {
            newSizes.sizeY = userScaleX;
        }
        if (sortXReturned == Sort.PLUS_Y)
        {
            newSizes.sizeY = autoScale.x;
        }
    }
    else if (sortYReturned == Sort.MINUS_Y)
    {
        if (sortZReturned == Sort.PLUS_X)
        {
            newSizes.sizeY = userScaleZ;
        }
        if (sortZReturned == Sort.PLUS_Y)
        {
            newSizes.sizeY = autoScale.z;
        }
    }

    //___________________________________________________________

    if (sortZReturned == Sort.PLUS_X)
    {
        newSizes.sizeZ = userScaleZ;
    }
    else if (sortZReturned == Sort.PLUS_Y)
    {
        newSizes.sizeZ = autoScale.z;
    }
    else if (sortZReturned == Sort.MINUS_X)
    {
        if (sortXReturned == Sort.PLUS_X)
        {
            newSizes.sizeZ = userScaleX;
        }
        if (sortXReturned == Sort.PLUS_Y)
        {
            newSizes.sizeZ = autoScale.x;
        }
    }
    else if (sortZReturned == Sort.MINUS_Y)
    {
        if (sortYReturned == Sort.PLUS_X)
        {
            newSizes.sizeZ = userScaleY;
        }
        if (sortYReturned == Sort.PLUS_Y)
        {
            newSizes.sizeZ = autoScale.y;
        }
    }

    return newSizes;
}

function eulerToRotationMatrix(rx is ValueWithUnits, ry is ValueWithUnits, rz is ValueWithUnits) returns Matrix
{
    // Order: Rotate X, then Y, then Z (Intrinsic? or Rz * Ry * Rx?)
    // Using R = Rz * Ry * Rx (Standard for fixed frame)

    // Using rotationAround().linear since rotationMatrix() is not available.
    const Rx = rotationAround(line(vector(0, 0, 0) * meter, vector(1, 0, 0)), rx).linear;
    const Ry = rotationAround(line(vector(0, 0, 0) * meter, vector(0, 1, 0)), ry).linear;
    const Rz = rotationAround(line(vector(0, 0, 0) * meter, vector(0, 0, 1)), rz).linear;

    // FeatureScript 3x3 matrices multiply as standard math
    return Rz * Ry * Rx;
}

function matrixToEuler(R) returns map
{
    if (R is array)
        R = matrix(R);
    else if (!(R is Matrix))
        R = identityMatrix(3);
    // R = [ cy*cz,  cz*sx*sy - cx*sz,  cx*cz*sy + sx*sz ]
    //     [ cy*sz,  cx*cz + sx*sy*sz, -cz*sx + cx*sy*sz ]
    //     [ -sy,    cy*sx,             cx*cy            ]

    var rx;
    var ry;
    var rz;

    // Check for gimbal lock (sy = +/- 1)
    if (abs(R[2][0]) >= 1 - 1e-8)
    {
        // Gimbal lock case.
        rz = 0 * radian;
        if (R[2][0] < 0) // sy = 1, ry = 90
        {
            ry = 90 * degree;
            rx = atan2(R[0][1], R[0][2]);
        }
        else // sy = -1, ry = -90
        {
            ry = -90 * degree;
            rx = atan2(-R[0][1], -R[0][2]);
        }
    }
    else
    {
        ry = asin(-R[2][0]);
        rx = atan2(R[2][1], R[2][2]);
        rz = atan2(R[1][0], R[0][0]);
    }

    return { "rx" : rx, "ry" : ry, "rz" : rz };
}

function isEven(n is number) returns boolean
{
    return n % 2 == 0;
}

function mergeArrays(array1, array2) returns array
{
    const qty2 = size(array2);

    for (var i = 0; i < qty2; i += 1)
    {
        array1 = append(array1, array2[i]);
    }

    return array1;
}

function matrixToArray(matrix) returns array
{
    var toReturn = [];
    const uQty = size(matrix);
    const vQty = size(matrix[0]);

    for (var u = 0; u < uQty; u += 1)
    {
        for (var v = 0; v < vQty; v += 1)
        {
            toReturn = append(toReturn, matrix[u][v]);
        }
    }

    return toReturn;
}

function getArrayNodeIndexFromUVMatrix(u, v, matrix) returns number
{
    const vCount = size(matrix[0]);
    return u * vCount + v;
}

function getUVNodeIndexesFromArrayNode(index is number, matrix) returns array
{
    const vCount = size(matrix[0]); // Number of columns per row.
    const u = floor(index / vCount);
    const v = index % vCount;
    return [u, v];
}


