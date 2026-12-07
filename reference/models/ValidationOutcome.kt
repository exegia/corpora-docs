@Serializable
data class ValidationOutcome(
    val `status`: ValidationStatus,
    val `reasons`: List<String>?,
    val `stats`: Map<String, Long>?,
)
