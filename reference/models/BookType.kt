@Serializable
enum class BookType {
    @SerialName("bible") Bible,
    @SerialName("commentary") Commentary,
    @SerialName("lexicon") Lexicon,
    @SerialName("biography") Biography,
    @SerialName("review") Review,
    @SerialName("manuscript") Manuscript,
    @SerialName("tanakh") Tanakh,
    @SerialName("quran") Quran,
    @SerialName("apocrypha") Apocrypha,
    @SerialName("regular") Regular
}
