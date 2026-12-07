/** Corpus with an inline annotation layer. */
export interface AnnotatedCorpus {
  /** Envelope version; supported version is ANNOTATED_CORPUS_VERSION. */
  formatVersion: string
  /** Complete corpus tree. */
  corpus: Corpus
  /** Inline layer including its original provenance. */
  annotations: InlineAnnotation[]
}
