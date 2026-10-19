import math,random,wave,struct
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'Assets/Sounds/Polished'
out.mkdir(parents=True, exist_ok=True)
sr=44100
random.seed(7)
def pluck(t,f,decay=9):
 if t<0:return 0
 return (1-math.exp(-t*160))*math.exp(-t*decay)*(math.sin(2*math.pi*f*t)+.22*math.sin(2*math.pi*f*2*t)+.06*math.sin(2*math.pi*f*3*t))
def save(name,duration,fn,level=.65):
 vals=[fn(i/sr) for i in range(int(duration*sr))];peak=max(abs(x) for x in vals) or 1
 vals=[int(max(-1,min(1,x/peak*level))*32767) for x in vals]
 with wave.open(str(out/(name+'.wav')),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(sr);w.writeframes(struct.pack('<'+'h'*len(vals),*vals))
 print(name, duration, 'seconds')
save('place',.22,lambda t:pluck(t,392,25)+.45*pluck(t,196,35)+random.uniform(-.09,.09)*math.exp(-t*75),.55)
save('rotate',.24,lambda t:pluck(t,660,22)+.6*pluck(t-.045,880,26),.40)
save('clear',.65,lambda t:sum(pluck(t-i*.055,f,9)*.6 for i,f in enumerate([523.25,659.25,783.99,1046.5])),.62)
save('combo',.85,lambda t:sum(pluck(t-i*.065,f,6)*.5 for i,f in enumerate([659.25,783.99,1046.5,1318.5])),.48)
save('shuffle',.40,lambda t:pluck(t,440,12)+pluck(t-.07,587.33,14)+pluck(t-.14,783.99,16)+random.uniform(-.10,.10)*math.sin(math.pi*min(1,t/.4))**2,.48)
save('bomb',.6,lambda t:math.sin(2*math.pi*(110*t-50*t*t))*math.exp(-t*12)*(1-math.exp(-t*180))+.22*random.uniform(-1,1)*math.exp(-t*16)+.4*pluck(t-.10,523.25,8),.64)
save('finish',1.2,lambda t:pluck(t,659.25,4)*.6+pluck(t-.15,523.25,4)*.7+pluck(t-.3,392,3)*.7,.42)
save('tap',.12,lambda t:pluck(t,880,40),.28)
# Seamless 24-second pad: all oscillators complete an integer number of cycles.
freqs=[round(f*24)/24 for f in [130.81,196,261.63,329.63,392]]
save('ambience',24,lambda t:sum(math.sin(2*math.pi*f*t+.4*i)*(.55+.18*math.sin(2*math.pi*t/24+i))/(i+2) for i,f in enumerate(freqs)),.32)
