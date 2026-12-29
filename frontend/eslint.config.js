import react from 'eslint-plugin-react'

export default [{
  files:['src/**/*.{jsx,js}'],
  languageOptions:{ parserOptions:{ ecmaFeatures:{ jsx:true } } },
  plugins:{ react },
  rules:{
    'no-dupe-keys':'error',
    'no-unreachable':'error',
    'no-duplicate-case':'error',
    'react/jsx-no-undef':'error',
    'react/jsx-no-duplicate-props':'error'
  }
}]
