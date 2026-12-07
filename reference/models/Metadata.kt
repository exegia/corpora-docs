@Serializable
data class Metadata(
    val `title`: String?,
    val `creators`: List<String>,
    val `language`: String?,
    val `publisher`: String?,
    val `date`: String?,
    val `description`: String?,
    val `identifier`: String?,
    val `rights`: String?,
    val `subjects`: List<String>,
    val `properties`: List<Property>,
)
