@Serializable
enum class InlineKind {
    @SerialName("emphasis") Emphasis,
    @SerialName("strong") Strong,
    @SerialName("quote") Quote,
    @SerialName("note") Note,
    @SerialName("reference") Reference,
    @SerialName("foreign") Foreign,
    @SerialName("term") Term,
    @SerialName("correction") Correction,
    @SerialName("supplied") Supplied,
    @SerialName("unclear") Unclear,
    @SerialName("other") Other
}
