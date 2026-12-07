@Serializable
data class NodeTypeCount(
    val `type`: String,
    val `count`: Long,
    val `avg_slots`: Double?,
    val `is_slot`: Boolean?,
)
