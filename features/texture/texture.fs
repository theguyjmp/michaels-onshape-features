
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

// CADSharp.
export import(path : "cbeb3dcf671e00785597bd76/144bf6a7fdc989e9e28ce5ea/a75ab01def146a42f55baa7f", version : "dc78e9b85c9f16ea9e131d3f");

// Quick pattern function.
import(path : "d7428eb41863d0f768ef41bf/84239564506bc4fb4b02367e/eace04e321a04b5f2894990f", version : "47b65324d6644ce5335b305f");

// Custom library function by Alex Kempen, Thanks Alex!
import(path : "4c21d0c3c89c0a81aadfdac6/636ff98c3710f0d81fcecbf8/3732a1478a38cc5723a9801f", version : "17c016200f841487aca7f892");

// Imports the texture studios.
// Architectural.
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

// Natural.
grass::import(path : "4917159009b6561e5b33fe25", version : "0b0963a9269309036e3f0e98");
stone::import(path : "7e9c5dbfd0191cc54e48cfe2", version : "990511563615ab9ffb340135");

// Shapes.
circle::import(path : "d2fb4670a270bf6f5c7be502", version : "0afa9ba607f2cfec70a201ec");
diamond::import(path : "2a45a78998b22ec49a4801d7", version : "6b398c4cfbba0ac9ccf82bdb");
hexagon::import(path : "77930bcf60bd10cc9773b684", version : "a9271a2029f412c709c6f68c");
onshapelogo::import(path : "09861f7f8f2ae257a0d231fb", version : "f45d2c853eecd3821f47dfb8");
pyramid::import(path : "f25e5f1b2bf2a31e0410fe4f", version : "fa1b9f55cf3da3820df46f98");
sphere::import(path : "cf28bb3cd3812586beedb19f", version : "550a6e75b8a34f327417eead");
square::import(path : "84784e5fa04cb6a8a5808ecb", version : "3e9e38df4865564ba69fa402");

// Imports icons.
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


// Enums & configuration types {


/**
 * Enum for how the texture bodies are combined with the model.
 *
 * @value NEW_BODIES : Create new bodies.
 * @value ADD : Add to the merge scope.
 * @value SUBTRACT : Subtract from the merge scope.
 * @value INTERSECT : Intersect with the merge scope.
 * @value SPLIT : Split.
 */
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

/**
 * Enum for the texture to pattern. The LABEL values are headings in the dropdown.
 *
 * @value LABEL_CUSTOM : Custom heading.
 * @value CUSTOM : Custom.
 * @value LABEL_ARCHITECTURAL : Architectural heading.
 * @value BAR_GRATING : Bar grating.
 * @value BEADED_BOARD : Beaded board.
 * @value BRICK : Brick.
 * @value DIAMOND_PLATE : Diamond plate.
 * @value EGG_AND_DART : Egg and dart.
 * @value EXPANDED_METAL : Expanded metal.
 * @value GREEK_KEYS : Greek keys.
 * @value PANEL_RAISED : Raised panel.
 * @value PANEL_FLAT : Flat panel.
 * @value TILE : Tile.
 * @value TONGUE_AND_GROOVE : Tongue and groove.
 * @value WIRE_MESH : Wire mesh.
 * @value WOOD_PLANK_ONE : Wood plank, style 1.
 * @value WOOD_PLANK_TWO : Wood plank, style 2.
 * @value WOOD_PLANK_THREE : Wood plank, style 3.
 * @value LABEL_NATURAL : Natural heading.
 * @value GRASS : Grass.
 * @value STONE : Stone.
 * @value LABEL_SHAPES : Shapes heading.
 * @value CIRCLE : Circle.
 * @value DIAMOND : Diamond.
 * @value HEXAGON : Hexagon.
 * @value ONSHAPE_LOGO : Onshape logo.
 * @value PYRAMID : Pyramid.
 * @value SPHERE : Sphere.
 * @value SQUARE : Square.
 */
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
    annotation { "Name" : "Panel (Raised)", "Icon" : panelraisedicon::BLOB_DATA } // Equally spaced panel equation (X-#*T)/(#+1).
    PANEL_RAISED,
    annotation { "Name" : "Panel (Flat)", "Icon" : panelflaticon::BLOB_DATA } // Equally spaced panel equation (X-#*T)/(#+1).
    PANEL_FLAT,
    annotation { "Name" : "Tile", "Icon" : tileicon::BLOB_DATA }
    TILE,
    annotation { "Name" : "Tongue & groove", "Icon" : tongueandgrooveicon::BLOB_DATA }
    TONGUE_AND_GROOVE,
    // annotation { "Name" : "Weave" }
    // WEAVE,
    annotation { "Name" : "Wire mesh", "Icon" : wiremeshicon::BLOB_DATA } // Has the wire weave.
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

/**
 * Enum for the pattern layout preset.
 *
 * @value GRID_RECTANGULAR : Rectangular grid.
 * @value GRID_CIRCULAR : Circular grid.
 * @value STAGGERED_U : Staggered in u.
 * @value STAGGERED_V : Staggered in v.
 * @value HERRINGBONE : Herringbone.
 * @value SUNFLOWER_FIBONACCI : Sunflower / Fibonacci.
 * @value CHEVRON : Chevron.
 */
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

/**
 * Enum for which nodes a configuration applies to.
 *
 * @value ALL : All nodes.
 * @value SELECTIVE : A selected column and row.
 * @value EVEN_COLUMNS : Even columns.
 * @value ODD_COLUMNS : Odd columns.
 * @value EVEN_ROWS : Even rows.
 * @value ODD_ROWS : Odd rows.
 */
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

/**
 * Enum for the type of change a configuration makes.
 *
 * @value MOVE : Move and rotate.
 * @value MIRROR : Mirror.
 * @value SCALE : Scale.
 * @value OTHER : Border, custom parameter or delete.
 */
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

/**
 * Enum for the reference location of a move.
 *
 * @value CURRENT_LOCATION : From the current location.
 * @value CENTER : From the center.
 * @value LEFT : From the left.
 * @value RIGHT : From the right.
 * @value TOP : From the top.
 * @value BOTTOM : From the bottom.
 */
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

/**
 * Enum required for the toggle buttons.
 *
 * @value PLUS_X : First state.
 * @value PLUS_Y : Second state.
 * @value MINUS_X : Third state.
 * @value MINUS_Y : Fourth state.
 */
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

/**
 * Enum for where a border is placed.
 *
 * @value ALL : All sides.
 * @value LEFT : Left side.
 * @value RIGHT : Right side.
 * @value TOP : Top side.
 * @value BOTTOM : Bottom side.
 * @value AROUND_EACH_PART : Around each part.
 */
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

/**
 * Enum for how parts are treated at the edges of the surface.
 *
 * @value DEFAULT : Default edge condition.
 * @value KEEP_ALL_PARTS : Save off surface parts.
 * @value TRIM_AT_EDGES : Trim parts at edges.
 */
export enum EdgeCondition
{
    annotation { "Name" : "Default edge condition" }
    DEFAULT,
    annotation { "Name" : "Save off surface parts" }
    KEEP_ALL_PARTS,
    annotation { "Name" : "Trim parts at edges" }
    TRIM_AT_EDGES
}

/**
 * Enum for the units of a custom parameter.
 *
 * @value LENGTH : A length.
 * @value ANGLE : An angle.
 * @value NONE : A unitless number.
 */
export enum CustomParameterUnits
{
    annotation { "Name" : "Length" }
    LENGTH,
    annotation { "Name" : "Angle" }
    ANGLE,
    annotation { "Name" : "Unitless" }
    NONE
}

/**
 * Enum for the data mode.
 *
 * @value LIVE : Use live data.
 * @value CACHED : Use cached data.
 */
export enum DataMode
{
    annotation { "Name" : "Live data" }
    LIVE,
    annotation { "Name" : "Cached data" }
    CACHED
}

/**
 * Enum for the main menu tab.
 *
 * @value SETTINGS : Settings tab.
 * @value EDITOR : Editor tab.
 */
export enum MainMenu
{
    annotation { "Name" : "Settings", "Icon" : settings::BLOB_DATA }
    SETTINGS,
    annotation { "Name" : "Editor", "Icon" : editor::BLOB_DATA }
    EDITOR
}

/**
 * Enum for the texture mode.
 *
 * @value PATTERN : Pattern.
 * @value SURFACE : Surface.
 */
export enum TextureMode
{
    annotation { "Name" : "Pattern", "Icon" : settings::BLOB_DATA }
    PATTERN,
    annotation { "Name" : "Surface", "Icon" : editor::BLOB_DATA }
    SURFACE
}

// Enums & configuration types }

// Constants & maps {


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

// Default Z size for each texture. A value of 0 * inch selects the automatic Z size.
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
            (inch) : [-10000, .999, 10000] // Auto scale: a value of .999 returns the auto scale size.
        } as LengthBoundSpec;

// Placeholder values.
const cutDepthPlaceholder = 0 * inch;

const gridAnglePlaceholder = 0 * degree;

// Manipulator ids and widget key prefixes.
const POINT_MANIPULATOR = "pointManipulator";
const TRIAD_MANIPULATOR = "triadManipulator";
const NODE_PREFIX = "n";
const CONFIG_PREFIX = "c";

// Constants & maps }

// UI precondition helpers {


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the dialog parameters for one node or config entry.
 *
 * @param widget {map} : Array item the parameters are stored in.
 * @param prefix {string} : Prefix added to each parameter key.
 */
predicate textureMenu(widget is map, prefix is string)
{
    // Name and scope parameters.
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

    // Config action selector.
    annotation { "Name" : "Config action", "UIHint" : "HORIZONTAL_ENUM" }
    widget[prefix ~ "action"] is ConfigAction;

    // Move.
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

    // Mirror.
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

    // Scale.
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

            // Y.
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

            // Z.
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

    // Other.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the dialog parameters of the settings tab.
 *
 * @param definition {map} : The feature definition.
 */
predicate settingsPredicate(definition is map)
{
    // Boolean parameters.
    annotation { "Name" : "Boolean", "UIHint" : "HORIZONTAL_ENUM" }
    definition.bool is BoolOpts;

    // Selection parameters.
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

    // Texture, column, row and rotation parameters.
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

    // Performance parameters.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates the dialog parameters of the editor tab.
 *
 * @param definition {map} : The feature definition.
 */
predicate editorPredicate(definition is map)
{
    // This hidden number changes the index of the selected point when it's clicked.
    annotation { "Name" : "Node index", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isInteger(definition.nodeIndex, { (unitless) : [0, 0, 1000000] } as IntegerBoundSpec);

    annotation { "Name" : "U node index", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isInteger(definition.uNodeIndex, { (unitless) : [0, 0, 1000000] } as IntegerBoundSpec);

    annotation { "Name" : "V node index", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isInteger(definition.vNodeIndex, { (unitless) : [0, 0, 1000000] } as IntegerBoundSpec);

    // Stored node data and reset buttons.
    annotation { "Name" : "Node data", "Default" : "{}", "UIHint" : UIHint.ALWAYS_HIDDEN }
    isAnything(definition.nodeData);

    annotation { "Name" : "Reset node", "UIHint" : UIHint.DISPLAY_SHORT }
    isButton(definition.resetSelected);

    annotation { "Name" : "Reset all", "UIHint" : UIHint.DISPLAY_SHORT }
    isButton(definition.resetAll);

    // Settings of the currently selected node.
    annotation { "Name" : "Current node", "Item name" : "Node", "UIHint" : [UIHint.UNCONFIGURABLE],
                "Driven query" : "entities", "Item label template" : "#nname" }
    definition.currentNode is array;
    for (var widget in definition.currentNode)
    {
        annotation { "Name" : "Entities", "Filter" : EntityType.FACE, "MaxNumberOfPicks" : 1, "UIHint" : [UIHint.ALWAYS_HIDDEN, UIHint.READ_ONLY] }
        widget.entities is Query;

        textureMenu(widget, NODE_PREFIX);
    }

    // Saved configurations.
    annotation { "Name" : "Config history", "Item name" : "Config", "Item label template" : "#cname", "UIHint" : UIHint.COLLAPSE_ARRAY_ITEMS }
    definition.configs is array;
    for (var widget in definition.configs)
    {
        textureMenu(widget, CONFIG_PREFIX);
    }
}

// UI precondition helpers }

// Feature definition {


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
        // Stops here when the feature is suppressed.
        if (definition.suppressFeature)
            return;

        definition.note = "[" ~ definition.uNodeIndex ~ ", " ~ definition.vNodeIndex ~ "]";

        // Updates the node data from the selected faces.
        definition.nodeData = convertMatrixNodeData(definition.nodeData);
        definition = handleFacesAndUVData(context, id, definition);

        // Creates the point manipulator for selecting a node.
        const mergedArrays = matrixToArray(definition.nodeData.originMatrix);
        const nodeIndex = getArrayNodeIndexFromUVMatrix(definition.uNodeIndex, definition.vNodeIndex, definition.nodeData.originMatrix);

        const pointManip = pointsManipulator({
                    "points" : mergedArrays,
                    "index" : nodeIndex
                });

        // Creates the triad manipulator for the selected node.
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

        // Adds the manipulators and reports the selected node.
        addManipulators(context, id, { (POINT_MANIPULATOR) : pointManip, (TRIAD_MANIPULATOR) : triadManip });

        if (!isUndefinedOrEmptyString(definition.note))
            reportFeatureInfo(context, id, definition.note);
    });

// Feature definition }

// Manipulator functions {

// IMPORTANT: This function is only triggered when the user clicks or drags a manipulator of any kind.

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Selects nodes and saves triad drags into the node configurations.
 *
 * @param definition {map} : The feature definition.
 * @param input {map} : New manipulator values keyed by manipulator id.
 *
 * @return {map} : Returns the updated definition.
 */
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

    // The currentNode reflects the config being edited.
    // It is updated below from the matching config.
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

            // Saves if the node has a scope and is modified or has a non-default scope.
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
                    // Creates a new config (happens when the scope was changed).
                    var newConf = syncNodeToConfig(oldNode, {});
                    definition.configs = append(definition.configs, newConf);
                }
            }
        }

        // Loads the newly selected node.
        // Simplified logic: stick to what the user clicked.
        var foundScope = ConfigScope.SELECTIVE;
        var foundU = definition.uNodeIndex;
        var foundV = definition.vNodeIndex;

        node[NODE_PREFIX ~ "scope"] = foundScope;
        node[NODE_PREFIX ~ "u"] = foundU;
        node[NODE_PREFIX ~ "v"] = foundV;
        node[NODE_PREFIX ~ "name"] = getScopeName(foundScope, foundU, foundV);

        // Loads values from the matching SELECTIVE config, or zero if there is none.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns whether a manipulator drag is along the X, Y or Z axis.
 *
 * @param dragType {ManipulatorDragTypeEnum} : Type of drag.
 *
 * @return {boolean} : Returns true for a linear drag.
 */
function isLinearDrag(dragType is ManipulatorDragTypeEnum)
{
    return dragType == ManipulatorDragTypeEnum.LINEAR_X || dragType == ManipulatorDragTypeEnum.LINEAR_Y || dragType == ManipulatorDragTypeEnum.LINEAR_Z;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Stores the dragged triad transform, relative to the node base, in the selected node.
 *
 * @param definition {map} : The feature definition.
 * @param triadTransform {Transform} : Transform from the triad manipulator.
 * @param dragType {ManipulatorDragTypeEnum} : Type of drag.
 *
 * @return {map} : Returns the updated definition.
 */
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

        triadMap.rotationMatrix = localTransform.linear; // Uses the local rotation.
        // The original code used the transposed linear part of the world triad transform.
        // Local space is used here, so rotation is local like translation.

        triadMap.dx = localTransform.translation[0];
        triadMap.dy = localTransform.translation[1];
        triadMap.dz = localTransform.translation[2];

        // Updates the rotation, assuming Euler extraction expects a local matrix.
        if (localTransform.linear != undefined)
        {
            triadMap.rotationMatrix = localTransform.linear;
        }
    }
    else
    {
        // Falls back to the world transform if the base is missing. This should not happen.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the index of the first config matching a scope. Selective scope must also match u and v.
 *
 * @param configs {array} : Array of config maps.
 * @param scope {ConfigScope} : Scope to find.
 * @param u {number} : Column index.
 * @param v {number} : Row index.
 *
 * @return {number} : Returns the index, or -1 if there is no match.
 */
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Copies node values into a config. A config without a scope also gets the node's scope and default move settings.
 *
 * @param node {map} : Node map with prefixed keys.
 * @param config {map} : Config map to update.
 *
 * @return {map} : Returns the updated config.
 */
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
    // Transform is forced to true only for new configs. It would be better to set it only when
    // there is a transform, but the existing pattern is kept so the "action" selection set by
    // the user in the dialog is not broken.

    return config;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Copies config values into a node and enables its transform controls.
 *
 * @param config {map} : Config map with prefixed keys.
 * @param node {map} : Node map to update.
 *
 * @return {map} : Returns the updated node.
 */
export function syncConfigToNode(config is map, node is map) returns map
{
    // Move
    node[NODE_PREFIX ~ "dx"] = config[CONFIG_PREFIX ~ "dx"];
    node[NODE_PREFIX ~ "dy"] = config[CONFIG_PREFIX ~ "dy"];
    node[NODE_PREFIX ~ "dz"] = config[CONFIG_PREFIX ~ "dz"];
    node[NODE_PREFIX ~ "rx"] = config[CONFIG_PREFIX ~ "rx"];
    node[NODE_PREFIX ~ "ry"] = config[CONFIG_PREFIX ~ "ry"];
    node[NODE_PREFIX ~ "rz"] = config[CONFIG_PREFIX ~ "rz"];
    node[NODE_PREFIX ~ "transform"] = true; // Enables the transform controls when a config is loaded.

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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Determines if a configuration should apply to a specific node based on scope rules.
 *
 * @param scope {ConfigScope} : Scope of the configuration.
 * @param confU {number} : Column index of the configuration.
 * @param confV {number} : Row index of the configuration.
 * @param nodeU {number} : Column index of the node.
 * @param nodeV {number} : Row index of the node.
 *
 * @return {boolean} : Returns true if the configuration applies to the node.
 */
export function shouldApplyConfigToNode(scope is ConfigScope, confU is number, confV is number, nodeU is number, nodeV is number) returns boolean
{
    if (scope == ConfigScope.ALL)
        return true;
    else if (scope == ConfigScope.SELECTIVE)
    {
        if (confU == nodeU && confV == nodeV)
            return true;
        // Corner master (0, 0): applies to all.
        else if (confU == 0 && confV == 0)
            return true;
        // Row master (0, v): applies to the entire row v.
        else if (confU == 0 && confV == nodeV)
            return true;
        // Column master (u, 0): applies to the entire column u.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Restores fields that are undefined in a new config from the old config.
 * This prevents data loss when UI fields are hidden (e.g., switching from Move to Mirror action).
 *
 * @param oldConfigs {array} : Configs before the edit.
 * @param newConfigs {array} : Configs after the edit.
 *
 * @return {array} : Returns the restored configs, or newConfigs if the sizes differ.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Rebuilds the offsets and rotation of every node by adding up all configs that apply to it.
 *
 * @param definition {map} : The feature definition.
 *
 * @return {map} : Returns the updated definition.
 */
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the display name of a configuration.
 *
 * @param scope {ConfigScope} : Scope of the configuration.
 * @param u {number} : Column index.
 * @param v {number} : Row index.
 *
 * @return {string} : Returns the name.
 */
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Adds a change in position and rotation to the matching config, or creates a new config.
 *
 * @param definition {map} : The feature definition.
 * @param scope {ConfigScope} : Scope of the configuration.
 * @param u {number} : Column index.
 * @param v {number} : Row index.
 * @param delta {map} : Map with dx, dy, dz lengths and rx, ry, rz angles.
 *
 * @return {map} : Returns the updated definition.
 */
function updateConfigFromDelta(definition is map, scope is ConfigScope, u is number, v is number, delta is map) returns map
{
    var found = false;
    var configs = definition.configs;
    var qty = size(configs);

    var matchIndex = -1;

    // Finds the last matching config.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sums the move offsets and rotations of every config that applies to one grid node.
 *
 * @param definition {map} : Feature definition.
 * @param u {number} : Column index of the node.
 * @param v {number} : Row index of the node.
 *
 * @return {{
 *              @field dx {length} : Total offset in x.
 *              @field dy {length} : Total offset in y.
 *              @field dz {length} : Total offset in z.
 *              @field rotationMatrix {Matrix} : Combined rotation of the matching configs.
 * }}
 */
function computeNodeFromConfigs(definition is map, u is number, v is number) returns map
{
    // Starts with no offset and no rotation.
    var totalDx = 0 * inch;
    var totalDy = 0 * inch;
    var totalDz = 0 * inch;
    var totalRot = identityMatrix(3);

    var configs = definition.configs;
    // Loops through the configs that move nodes.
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

            // Checks whether the config scope includes this node.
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

            // Adds the offset and rotation of the config.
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

// Manipulator functions }

// Edit logic {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Keeps the nodes, configs and returned values in step with the user input in the feature dialog.
 * This function is only triggered by user inputs directly into the UI.
 * It returns values back to the input boxes for the user.
 *
 * @param oldDefinition {map} : Definition before the change.
 * @param definition {map} : Current definition.
 * @param isCreating {boolean} : True while the feature is being created.
 * @param specifiedParameters {map} : Parameters that the user has set.
 * @param clickedButton {string} : Name of the button that was clicked.
 *
 * @return {map} : The updated definition.
 */
export function editLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean, specifiedParameters is map, clickedButton is string) returns map
{
    // Updates the CADSharp link.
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


    // Handles the reset buttons.
    if (clickedButton == "resetSelected")
    {
        definition = handleResetSelectedButton(definition);
    }

    if (clickedButton == "resetAll")
    {
        definition = handleResetAllButton(definition);
        needsRecalc = true;
    }

    // Ensures the user can only change the node preview object by selecting a node with the manipulator.
    if (oldDefinition.currentNode != undefined && size(definition.currentNode) != size(oldDefinition.currentNode) && size(definition.currentNode) != 1)
    {
        definition.currentNode = [oldDefinition.currentNode[0]];
    }

    // Sync UI changes from CurrentNode to Configs.
    definition = syncCurrentNodeToConfigs(oldDefinition, definition);

    // Rebuild NodeData from Configs.
    definition = applyConfigsToNodeData(definition);

    // Syncs configs back to currentNode (if configs were edited).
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


    // Prints which arrays changed, for debugging.
    if (definition.currentNode != oldDefinition.currentNode)
    {
        println("Current Node Array Changed *****************");
    }

    if (definition.configs != oldDefinition.configs)
    {
        println("Configs Array Changed ===========");
    }

    // debug(context, size(definition.currentNode), DebugColor.RED);

    // Handles regeneration.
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

        // Auto-switches the active node when a config is edited directly in the UI array.
        // Only switches if the array size changed (new config added), or a scope changed in the configs array UI.
        // Does not switch if the change came from a currentNode sync, which happens on node selection.
        var shouldAutoSwitch = false;
        var targetConfigIndex = -1;

        // Checks if the array size changed (new config added or removed).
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
                    // Makes sure this was not from handleScopeChange (currentNode sync).
                    // If currentNode also changed, this was from the user selecting a different node.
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
 * Returns the config map unchanged. Constructs a configuration map template.
 * Delete everything but the autofilled map after insertion.
 * Keys of the config map, with their types and meanings:
 * - cname (string): Configuration name.
 * - cscope (ConfigScope): Configuration scope.
 * - cu (number): Column index, if cscope is SELECTIVE.
 * - cv (number): Row index, if cscope is SELECTIVE.
 * - caction (ConfigAction): Configuration action.
 * - ctransform (boolean): Enables transform, if caction is MOVE.
 * - cSelectiveRowColumnLogicReturn (boolean): Internal control flag.
 * - cmoveFrom (MoveFrom): Reference for movement.
 * - cdx, cdy, cdz (length): Translation, if ctransform.
 * - cobAngle (angle): Rotation angle, if ctransform.
 * - coverrideUParameter, coverrideVParameter (boolean): Override the u or v parameter.
 * - cuParameter, cvParameter (number): U and v parameters on the uv grid.
 * - cmirror (boolean): Enables mirror, if caction is MIRROR.
 * - cmirrorX, cmirrorY, cmirrorZ (boolean): Mirror along the X, Y or Z axis.
 * - cscale (boolean): Enables scale, if caction is SCALE.
 * - csortXReturned, csortYReturned, csortZReturned (Sort): Hidden sort controls.
 * - csizeX, csizeY, csizeZ (length): Size, if the matching returned sort is PLUS_X.
 * - csortX, csortY, csortZ (Sort): Sort options.
 * - cborder (boolean): Enables border, if caction is OTHER.
 * - cedgeCondition (EdgeCondition): Edge condition, if cborder.
 * - cborderLocation (BorderLocation): Border location, if cborder.
 * - cborderOffset (length): Border offset, if cborder.
 * - ccustomParameter (boolean): Enables custom parameter, if caction is OTHER.
 * - ccustomParameterID (string): Custom parameter ID.
 * - ccustomParameterUnits (CustomParameterUnits): Custom parameter units.
 * - ccustomParameterLength (length): Custom parameter length.
 * - ccustomParameterAngle (angle): Custom parameter angle.
 * - ccustomParameterInteger (number): Custom parameter integer value.
 * - cdelete (boolean): Enables the delete action, if caction is OTHER.
 *
 * @param config {map} : Configuration map with the keys listed above.
 *
 * @return {map} : Configuration map containing all specified settings.
 */
export function configTemplateHelper(context is Context, config is map) returns map
{
    return config;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Resets the current node to zero position and rotation, and clears all other properties.
 *
 * @param node {map} : Current node data.
 *
 * @return {map} : The updated node.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Handles the "Reset Selected" button click.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Handles the "Reset All" button click.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
 */
function handleResetAllButton(definition is map) returns map
{
    // Clears the stored node data and configs.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Checks if a node has been modified from default values.
 *
 * @param node {map} : Current node data.
 *
 * @return {boolean} : True if the node differs from the default values.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Handles a scope change by creating a new config with the new scope.
 * A config at another scope or location is preserved.
 *
 * @param definition {map} : Feature definition.
 * @param node {map} : Current node data.
 * @param oldScope {ConfigScope} : Scope before the change.
 * @param oldU {number} : Column index of the node.
 * @param oldV {number} : Row index of the node.
 *
 * @return {map} : The updated definition.
 */
function handleScopeChange(definition is map, node is map, oldScope is ConfigScope, oldU is number, oldV is number) returns map
{
    var newScope = node[NODE_PREFIX ~ "scope"];

    // Does not modify the existing config, only creates a new one with the new scope.
    // The old config is preserved as is.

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
    // Otherwise keeps the current node values (position, rotation, etc.) and only changes the scope.

    // IMPORTANT: Immediately saves the new config so visual changes apply.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Handles a value change by updating or creating a config.
 *
 * @param definition {map} : Feature definition.
 * @param node {map} : Current node data.
 * @param u {number} : Column index of the node.
 * @param v {number} : Row index of the node.
 *
 * @return {map} : The updated definition.
 */
function handleValueChange(definition is map, node is map, u is number, v is number) returns map
{
    // Updates the matching config, or adds one if the node was modified.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Syncs currentNode changes to the configs array.
 *
 * @param oldDefinition {map} : Definition before the change.
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
 */
function syncCurrentNodeToConfigs(oldDefinition is map, definition is map) returns map
{
    // Stops if there is no node or nothing changed.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Finds an appropriate node for a given config scope.
 * Returns the coordinates of a node that matches the scope.
 *
 * @param scope {ConfigScope} : Scope of the config.
 * @param confU {number} : Column index stored in the config.
 * @param confV {number} : Row index stored in the config.
 * @param uCount {number} : Number of columns.
 * @param vCount {number} : Number of rows.
 *
 * @return {array} : The u and v indexes of the node.
 */
function findNodeForScope(scope is ConfigScope, confU is number, confV is number, uCount is number, vCount is number) returns array
{
    if (scope == ConfigScope.ALL)
    {
        // For ALL scope, returns the corner master (0,0).
        return [0, 0];
    }
    else if (scope == ConfigScope.SELECTIVE)
    {
        // For SELECTIVE, uses the config's specified u and v.
        return [confU, confV];
    }
    else if (scope == ConfigScope.EVEN_COLUMNS)
    {
        // Finds the first even column (u=2 if it exists, else u=0).
        return [uCount > 2 ? 2 : 0, 0];
    }
    else if (scope == ConfigScope.ODD_COLUMNS)
    {
        // Finds the first odd column (u=1 if it exists).
        return [uCount > 1 ? 1 : 0, 0];
    }
    else if (scope == ConfigScope.EVEN_ROWS)
    {
        // Finds the first even row (v=2 if it exists, else v=0).
        return [0, vCount > 2 ? 2 : 0];
    }
    else if (scope == ConfigScope.ODD_ROWS)
    {
        // Finds the first odd row (v=1 if it exists).
        return [0, vCount > 1 ? 1 : 0];
    }

    return [0, 0]; // Fallback to corner master.
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Syncs configs back to currentNode after the configs array is edited in the UI.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
 */
function syncConfigsToCurrentNode(definition is map) returns map
{
    if (size(definition.currentNode) == 0)
        return definition;

    // Defaults the node scope to selective.
    var node = definition.currentNode[0];
    if (node[NODE_PREFIX ~ "scope"] == undefined)
        node[NODE_PREFIX ~ "scope"] = ConfigScope.SELECTIVE;

    // Loads the matching config into the node.
    var matchIndex = findMatchingConfig(definition.configs, node[NODE_PREFIX ~ "scope"], definition.uNodeIndex, definition.vNodeIndex);
    if (matchIndex != -1)
    {
        node = syncConfigToNode(definition.configs[matchIndex], node);
        definition.currentNode = [node];
    }

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Handles regeneration when the face or dimensions change.
 *
 * @param oldDefinition {map} : Definition before the change.
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
 */
function handleRegeneration(context is Context, id is Id, oldDefinition is map, definition is map) returns map
{
    definition = handleFacesAndUVData(context, id, definition);
    definition = applyConfigsToNodeData(definition);
    definition = syncConfigsToCurrentNode(definition);
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Handles the quick rotate button by rotating 90 degrees.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
 */
function handleQuickRotate(definition is map) returns map
{
    definition.rotation += 90 * degree;
    if (definition.rotation >= 360 * degree)
        definition.rotation -= 360 * degree;
    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Sets the default texture when the user clicks a label.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Updates config names based on scope.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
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
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Processes the config array when changes are detected and updates auto-scale and UI flags.
 *
 * @param oldDefinition {map} : Definition before the change.
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
 */
function processConfigArray(context is Context, id is Id, oldDefinition is map, definition is map) returns map
{
    // Stops if the configs have not changed.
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

// Edit logic }

// Core logic helpers {

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Casts the stored node origins and triad bases back to their vector and coordinate system types.
 *
 * @param nodeData {map} : Matrices of node origins and triad data.
 *
 * @return {map} : The converted node data.
 */
function convertMatrixNodeData(nodeData) returns map
{
    if (nodeData == {} || nodeData.originMatrix[0][0] == 0)
        return nodeData;

    const uQty = size(nodeData.originMatrix);
    const vQty = size(nodeData.originMatrix[0]);

    // Loops through every node of the matrices.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Casts every entry of an array of origins to a vector.
 *
 * @param originArray {array} : Origins to convert.
 *
 * @return {array} : The converted origins.
 */
function convertArrayNodeDataOrigins(originArray) returns array
{
    const qtyOrigin = size(originArray);

    for (var i = 0; i < qtyOrigin; i += 1)
    {
        originArray[i] = originArray[i] as Vector;
    }

    return originArray;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Calculates the u and v counts from the texture width inputs by sampling the faces.
 *
 * @param definition {map} : Feature definition.
 * @param rotation {angle} : Rotation of the pattern.
 * @param evFaces {array} : Faces to measure.
 * @param qty {number} : Number of faces.
 *
 * @return {map} : The updated definition.
 */
function calculateUVCount(context is Context, definition is map, rotation is ValueWithUnits, evFaces is array, qty is number) returns map
{
    // Loops through each face. The last face measured sets the counts.
    for (var i = 0; i < qty; i += 1)
    {
        const thisFace = evFaces[i];

        if (definition.uInput || definition.vInput)
        {
            var sumUCount = 0;
            var sumVCount = 0;
            var validSamples = 0;
            const samples = 5; // 5x5 grid = 25 samples.

            // Rotates the sample directions by the pattern rotation plus 90 degrees.
            const loopRotation = rotation + 90 * degree;
            const cosTheta = cos(loopRotation);
            const sinTheta = sin(loopRotation);

            // Samples a grid of points across the face.
            for (var uStep = 0; uStep < samples; uStep += 1)
            {
                for (var vStep = 0; vStep < samples; vStep += 1)
                {
                    // Pad range 0.05 to 0.95.
                    const tU = 0.05 + (uStep / (samples - 1)) * 0.90;
                    const tV = 0.05 + (vStep / (samples - 1)) * 0.90;
                    const dt = 0.01;

                    // Centers the parameters on the middle of the face.
                    const cU = tU - 0.5;
                    const cV = tV - 0.5;

                    // Takes the point and two small steps along v and u.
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
                        // Measures how far the small parameter steps move on the face.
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

            // Averages the valid samples into the counts.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Builds the node data matrices of positions and rotations for every instance on the face, with border master nodes, and applies the configs.
 * This is run in the feature body as well as edit logic, so be mindful of how the main definition is modified.
 *
 * @param definition {map} : Feature definition.
 *
 * @return {map} : The updated definition.
 */
function handleFacesAndUVData(context, id, definition) returns map
{
    // Sets up the face, rotation and cleanup queries.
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

    // Replaces the faces with an approximated surface if requested.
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

    // Updates the u and v counts.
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

    // Creates the node data matrices the first time.
    if (definition.nodeData == {})
    {
        definition.nodeData.originMatrix = parameterMatrix;
        definition.nodeData.triadMapMatrix = parameterMatrix;
    }

    const targetUCount = definition.uCount + 1; // Add 1 for the border master nodes.
    const targetVCount = definition.vCount + 1;

    // Resizes the matrices to match the uv count if they are too large.
    while (size(definition.nodeData.originMatrix) > targetUCount)
        definition.nodeData.originMatrix = removeElementAt(definition.nodeData.originMatrix, size(definition.nodeData.originMatrix) - 1);

    while (size(definition.nodeData.triadMapMatrix) > targetUCount)
        definition.nodeData.triadMapMatrix = removeElementAt(definition.nodeData.triadMapMatrix, size(definition.nodeData.triadMapMatrix) - 1);

    // Resizes the matrices to match the uv count if they are too small.
    for (var u = 0; u < targetUCount; u += 1)
    {
        if (u >= size(definition.nodeData.originMatrix))
        {
            definition.nodeData.originMatrix = append(definition.nodeData.originMatrix, makeArray(targetVCount, 0));
            definition.nodeData.triadMapMatrix = append(definition.nodeData.triadMapMatrix, makeArray(targetVCount, 0));
        }

        // Trims excess elements from the matrices.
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

    // Reads the configs to apply.
    var configs = definition.configs;
    const qtyConfigs = size(configs);

    // Create tangent planes.
    for (var i = 0; i < qty; i += 1)
    {
        const thisFace = evFaces[i];

        // rotation += 90 * degree;
        const cosTheta = cos(rotation);
        const sinTheta = sin(rotation);

        // Loops through the grid to calculate the surface parameter of each node.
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
                    // Detects the surface type for correct mapping.
                    // Polar mapping (seamless) for spheres, cylinders, cones, toruses and revolved faces.
                    // Cartesian mapping (standard) for planes, extrusions and freeform faces.
                    const isPolar = !isQueryEmpty(context, qGeometry(thisFace, GeometryType.SPHERE)) ||
                        !isQueryEmpty(context, qGeometry(thisFace, GeometryType.CYLINDER)) ||
                        !isQueryEmpty(context, qGeometry(thisFace, GeometryType.CONE)) ||
                        !isQueryEmpty(context, qGeometry(thisFace, GeometryType.TORUS)) ||
                        !isQueryEmpty(context, qGeometry(thisFace, GeometryType.REVOLVED));

                    const totalPoints = definition.uCount * definition.vCount;
                    const flatIndex = u * definition.vCount + v;

                    const goldenAngle = PI * (3 - sqrt(5)) * radian; // Golden angle, about 137.5 degrees.
                    const theta = flatIndex * goldenAngle + rotation;
                    const r = sqrt(flatIndex / totalPoints);

                    if (isPolar)
                    {
                        // Polar mapping: maps the angle to U (wrapping) and the radius to V (pole to rim).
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

            // Evaluates the row at once, falling back to single points if that fails.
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

        // Distance of the border master nodes from the grid.
        const borderManipOffset = 2 * inch;

        // Step 1: Adds a new plane to each row by inserting a new column at index 0.
        // A valid plane in the row is needed to use as reference.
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
            // Finds the first valid plane in this column, checking all u rows.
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

        // Measures the size of the matrix with the border.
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

                // Builds the node coordinate system from the rotation and flipped normal.
                var thisCsys = coordSystem(p);
                thisCsys = rotationAround(line(p.origin, p.normal), rotation) * thisCsys;
                thisCsys = flipNormal ? coordSystem(thisCsys.origin, -1 * thisCsys.xAxis, -1 * thisCsys.zAxis) : thisCsys;

                // Creates the triad data of a new node.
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

                // Applies configurations (group scopes).
                for (var g = 0; g < qtyConfigs; g += 1)
                {
                    var conf = configs[g];
                    var scope = conf[CONFIG_PREFIX ~ "scope"];
                    var confU = conf[CONFIG_PREFIX ~ "u"];
                    var confV = conf[CONFIG_PREFIX ~ "v"];

                    if (shouldApplyConfigToNode(scope, confU, confV, u, v))
                    {
                        // Only applies position data if it exists (may be undefined when the action is not MOVE).
                        var dx = conf[CONFIG_PREFIX ~ "dx"];
                        var dy = conf[CONFIG_PREFIX ~ "dy"];
                        var dz = conf[CONFIG_PREFIX ~ "dz"];

                        if (dx != undefined && dy != undefined && dz != undefined)
                        {
                            definition.nodeData.triadMapMatrix[u][v].dx += dx;
                            definition.nodeData.triadMapMatrix[u][v].dy += dy;
                            definition.nodeData.triadMapMatrix[u][v].dz += dz;
                        }

                        // Combines rotations. This is a simple accumulation by matrix multiplication for now.
                        var confRx = conf[CONFIG_PREFIX ~ "rx"];
                        var confRy = conf[CONFIG_PREFIX ~ "ry"];
                        var confRz = conf[CONFIG_PREFIX ~ "rz"];

                        if (confRx != undefined && confRy != undefined && confRz != undefined &&
                            (confRx != 0 * degree || confRy != 0 * degree || confRz != 0 * degree))
                        {
                            var currentRot = definition.nodeData.triadMapMatrix[u][v].rotationMatrix;
                            var currentMatrix = (currentRot == undefined) ? identityMatrix(3) : matrix(currentRot);
                            var configMatrix = eulerToRotationMatrix(confRx, confRy, confRz);
                            // CRITICAL: Transposes to match the storage convention (the manipulator stores the transpose).
                            definition.nodeData.triadMapMatrix[u][v].rotationMatrix = transpose(currentMatrix * configMatrix);
                        }
                    }
                }

                // Pure config summation logic: inheritance was removed to match the config array UI behavior.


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

                // Transforms the position (only applies offsets to the base position).
                const newOrigin = toWorld(thisCsys, vector(dx, dy, dz));
                const csysPlane = plane(newOrigin, rotatedZAxis, rotatedXAxis);
                thisCsys = coordSystem(csysPlane);
                tangentPlanesMatrix[u][v] = plane(thisCsys);

                // Stores the final transform and origin of the node.
                var localDirection = vector(dx, dy, dz);
                definition.nodeData.triadMapMatrix[u][v].transform = transform(localDirection);
                definition.nodeData.originMatrix[u][v] = thisCsys.origin;

                // Marks the border master nodes with colored points.
                if (u == 0 && v != 0)
                    addDebugPoint(context, thisCsys.origin, DebugColor.CYAN);

                if (v == 0 && u != 0)
                    addDebugPoint(context, thisCsys.origin, DebugColor.MAGENTA);

                if (v == 0 && u == 0)
                    addDebugPoint(context, thisCsys.origin, DebugColor.YELLOW);

            }
        }
    }

    // Deletes the temporary approximated surface.
    if (!isQueryEmpty(context, toDelete))
    {
        opDeleteBodies(context, id + "deleteBodiesCleanUp", {
                    "entities" : toDelete
                });
    }

    return definition;
}

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the min and max parameter at the specified u or v position. TODO: not implemented yet, the body is empty.
 * For example, if a V value of (0, 0.75) is given, this will return the min and max U values on the face.
 *
 * @param face {query} : Face to measure.
 * @param UOrVPos {Vector} : The u or v position.
 *
 * @return {array} : The min and max parameter.
 */
function getFaceParameterBoundariesAlongUV(context is Context, face is Query, UOrVPos is Vector) returns array
{

}

// Core logic helpers }

// Geometric & utility helpers {


/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Applies the selected boolean operation or face split between the new parts and the merge scope.
 *
 * @param bool {BoolOpts} : Boolean operation to perform.
 * @param face {query} : Faces to split.
 * @param parts {query} : Newly created parts.
 * @param mergeScope {query} : Bodies to boolean with.
 * @param keepTools {boolean} : If true, the new parts are not deleted.
 * @param keepTargets {boolean} : If false, the merge scope is deleted after an intersect.
 */
function booleanOperation(context is Context, id is Id, bool, face, parts, mergeScope, keepTools, keepTargets)
{
    // Handles the body booleans. Splitting is handled separately.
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

                // With no merge scope, unions the new parts into the first part.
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

                // Intersects a copy of the merge scope so the originals remain.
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

            // Ignores a failed boolean so that the feature still regenerates.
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

    // Deletes the tools and targets that are not being kept.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Measures the face along u and v and returns a default instance size for the current counts.
 *
 * @param surface {query} : Face to measure.
 * @param uCount {number} : Number of columns.
 * @param vCount {number} : Number of rows.
 * @param patternType {Pattern} : Selected pattern.
 * @param texture {Texture} : Selected texture.
 *
 * @return {{
 *              @field x {length} : Size along u.
 *              @field y {length} : Size along v.
 *              @field z {length} : Preset depth of the texture, or half of x.
 *              @field boundaryX {length} : Length of the face along u.
 *              @field boundaryY {length} : Length of the face along v.
 * }}
 */
function autoScale(context is Context, id is Id, surface, uCount, vCount, patternType, texture)
{
    var autoScale = {};
    var xSplineResolution = 10;
    var ySplineResolution = 10;
    var xSamples = [];
    var ySamples = [];
    var boundaryX;
    var boundaryY;

    // Samples points along the u and v directions of the face.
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

    // Measures the length of a spline through each set of points, then deletes the splines.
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Chooses the X, Y and Z sizes from the state of each sort toggle button.
 * Each axis can use the user value, the automatic value or the value chosen for another axis.
 *
 * @param sortXReturned {Sort} : The toggle state for X.
 * @param sortYReturned {Sort} : The toggle state for Y.
 * @param sortZReturned {Sort} : The toggle state for Z.
 * @param userScaleX {length} : The user entered X size.
 * @param userScaleY {length} : The user entered Y size.
 * @param userScaleZ {length} : The user entered Z size.
 * @param autoScale {map} : The automatic sizes, with keys x, y and z.
 *
 * @return {{
 *              @field sizeX {length} : The size along X.
 *              @field sizeY {length} : The size along Y.
 *              @field sizeZ {length} : The size along Z.
 * }}
 */
function sortButtons(context is Context, id is Id, sortXReturned, sortYReturned, sortZReturned, userScaleX, userScaleY, userScaleZ, autoScale)
{
    // Creates an empty map to be updated.
    var newSizes = {};
    newSizes.sizeX;
    newSizes.sizeY;
    newSizes.sizeZ;

    // Chooses the X size.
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


    // Chooses the Y size.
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
        // Chooses the Z size.
        if (sortZReturned == Sort.PLUS_X)
        {
            newSizes.sizeY = userScaleZ;
        }
        if (sortZReturned == Sort.PLUS_Y)
        {
            newSizes.sizeY = autoScale.z;
        }
    }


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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Creates a rotation matrix from Euler angles, rotating about the fixed X, then Y, then Z axis.
 *
 * @param rx {ValueWithUnits} : The rotation about X.
 * @param ry {ValueWithUnits} : The rotation about Y.
 * @param rz {ValueWithUnits} : The rotation about Z.
 *
 * @return {Matrix} : The combined 3 by 3 rotation matrix.
 */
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

/**
 * INTENDED FOR INTERNAL USE ONLY
 *
 * Returns the Euler angles of a rotation matrix, the reverse of eulerToRotationMatrix.
 * Input that is neither an array nor a matrix is treated as the identity.
 *
 * @param R {Matrix} : A 3 by 3 rotation matrix, or its rows as an array.
 *
 * @return {{
 *              @field rx {ValueWithUnits} : The rotation about X.
 *              @field ry {ValueWithUnits} : The rotation about Y.
 *              @field rz {ValueWithUnits} : The rotation about Z.
 * }}
 */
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

/**
 * Checks whether a number is even.
 *
 * @param n {number} : The number to check.
 *
 * @return {boolean} : True when the number is even.
 */
function isEven(n is number) returns boolean
{
    return n % 2 == 0;
}

/**
 * Appends every element of one array to another.
 *
 * @param array1 {array} : The first array.
 * @param array2 {array} : The array to append.
 *
 * @return {array} : The combined array.
 */
function mergeArrays(array1, array2) returns array
{
    const qty2 = size(array2);

    for (var i = 0; i < qty2; i += 1)
    {
        array1 = append(array1, array2[i]);
    }

    return array1;
}

/**
 * Flattens a two dimensional array into one array, row by row.
 *
 * @param matrix {array} : Array of rows.
 *
 * @return {array} : The flattened values.
 */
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

/**
 * Returns the index in the flattened array of a node at row u and column v.
 *
 * @param u {number} : The row index.
 * @param v {number} : The column index.
 * @param matrix {array} : The two dimensional array, used for its column count.
 *
 * @return {number} : The flat index.
 */
function getArrayNodeIndexFromUVMatrix(u, v, matrix) returns number
{
    const vCount = size(matrix[0]);
    return u * vCount + v;
}

/**
 * Returns the row and column of a node from its index in the flattened array.
 *
 * @param index {number} : The flat index.
 * @param matrix {array} : The two dimensional array, used for its column count.
 *
 * @return {array} : The u and v indexes.
 */
function getUVNodeIndexesFromArrayNode(index is number, matrix) returns array
{
    const vCount = size(matrix[0]); // Number of columns per row.
    const u = floor(index / vCount);
    const v = index % vCount;
    return [u, v];
}

// Geometric & utility helpers }
