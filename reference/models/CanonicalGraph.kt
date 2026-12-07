@Serializable
data class CanonicalGraph(
    val `schemaVersion`: String,
    val `corpus`: Map<String, JsonElement>? = null,
    val `work`: Map<String, JsonElement>,
    val `edition`: Map<String, JsonElement>,
    val `sourceAsset`: Map<String, JsonElement>,
    val `nodes`: List<Map<String, JsonElement>>,
    val `fragments`: List<Map<String, JsonElement>>,
)
