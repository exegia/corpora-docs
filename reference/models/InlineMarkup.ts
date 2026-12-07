/** Neutral representation of source inline markup. */
export interface InlineMarkup {
  /** Neutral semantic classification of source inline markup. */
  kind: InlineKind
  /** Source attributes with namespace-qualified keys; values are not resolved. */
  attributes: Property[]
}
