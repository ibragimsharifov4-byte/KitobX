import { readFileSync } from 'node:fs'
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// target — адрес твоего WebApi
const assets = {
  'worker.min.js':'tesseract.js/dist/worker.min.js',
  'core.js':'tesseract.js-core/tesseract-core-lstm.wasm.js',
  'rus.traineddata.gz':'@tesseract.js-data/rus/4.0.0_best_int/rus.traineddata.gz',
  'eng.traineddata.gz':'@tesseract.js-data/eng/4.0.0_best_int/eng.traineddata.gz'
}
const ocr = {
  name: 'local-ocr',
  configureServer(server) {
    server.middlewares.use('/ocr', (req,res,next)=>{
      const key=req.url.slice(1)
      if(!Object.hasOwn(assets,key))return next()
      res.setHeader('Content-Type',key.endsWith('.js')?'text/javascript':'application/octet-stream')
      res.end(readFileSync('node_modules/'+assets[key]))
    })
  },
  generateBundle() {
    for(const [key,path] of Object.entries(assets))
      this.emitFile({type:'asset',fileName:'ocr/'+key,source:readFileSync('node_modules/'+path)})
  }
}

export default defineConfig({
  plugins: [react(),ocr],
  server: { port: 3000, proxy: { '/api': { target: 'http://localhost:5000', secure: false }, '/uploads': { target: 'http://localhost:5000', secure: false } } }
})
